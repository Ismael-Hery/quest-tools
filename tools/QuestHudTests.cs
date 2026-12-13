// Compile alongside FrameWindow.cs. No Unity runtime, controllers or audio needed.
using System;
using QuestPerformance;

static class QuestHudTests
{
    static void Check(bool success, string message)
    {
        if (!success) throw new Exception(message);
    }

    static void Main()
    {
        var window = new FrameWindow();
        double now = 0;
        window.Record(now);
        for (int i = 0; i < 240; i++) window.Record(now += 1.0 / 120);
        window.Record(now += .055);
        window.Summarize(now, 1000f / 120, true);
        Check(window.Slow == 1 && window.Worst == 55 && window.Peaks[39] == 55, "spike");
        Check(Math.Abs(window.P99 - 8.333) < .01, "nearest-rank P99");
        for (int i = 0; i < 1250; i++) window.Record(now += 1.0 / 120);
        window.Summarize(now, 1000f / 120, true);
        Check(window.Slow == 1 && Array.TrueForAll(window.Peaks, p => p < 9), "10s vs 30s");
        for (int i = 0; i < 5000; i++) window.Record(now += 1.0 / 120);
        window.Summarize(now, 1000f / 120, true);
        Check(window.Slow == 0 && Math.Abs(window.Fps - 120) < .01 && window.SessionMax == 55, "ring rollover");
        window.Clear();
        window.Record(now += 90);
        window.Record(now += 1.0 / 36);
        window.Summarize(now, 2000f / 72, true);
        Check(window.Worst < 28 && window.Slow == 0 && window.SessionMax == 55, "focus and AppSW");
        window.Clear(true);
        Check(window.Duration == 0 && window.SessionMax == 0 && window.Worst == 0, "reset");
        var y = new HudButton();
        y.Step(true, 0); y.Step(false, .01);
        Check(!y.Visible, "held at launch");
        y.Step(true, .1); y.Step(false, .2);
        Check(y.Visible && !y.Details, "short open");
        y.Step(true, .4); y.Step(true, 1.5); y.Step(false, 2);
        Check(y.Visible && y.Details, "hold once");
        y.Step(true, 2.1); y.Step(false, 2.2); y.Step(true, 2.3);
        Check(y.Step(false, 2.4) && y.Visible && y.Details, "double reset");
        y.Step(true, 2.6); y.Step(false, 2.7); y.Step(false, 3.2);
        Check(!y.Visible, "close detail");
        y.Disarm(); y.Step(true, 4); y.Step(false, 6);
        Check(!y.Visible, "held on focus");
        y.Step(true, 7); y.Step(false, 8.2);
        Check(y.Visible && y.Details, "open detail from hidden");
        Console.WriteLine("Quest HUD: history, spikes, P99, AppSW, reset and gestures OK.");
    }
}
