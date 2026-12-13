#if UNITY_EDITOR || (UNITY_ANDROID && QUEST_TEST_HUD)
using System;

namespace QuestPerformance
{
    // One interval per Unity frame. A long interval is not a compositor drop.
    internal sealed class FrameWindow
    {
        const int Capacity = 4096; // More than 30 s at 120 Hz.
        const int Mask = Capacity - 1;
        readonly double[] ends = new double[Capacity];
        readonly float[] intervals = new float[Capacity];
        readonly float[] sorted = new float[Capacity];
        int start, count;
        double previous = -1;
        public readonly float[] Peaks = new float[40];

        public float Duration, Fps, P99, Worst, WorstAge;
        public int Slow;
        public float SessionMax { get; private set; }
        public double SessionMaxAt { get; private set; }

        public void Clear(bool resetSession = false)
        {
            previous = -1;
            start = count = 0;
            if (resetSession) { SessionMax = 0; SessionMaxAt = 0; }
            Summarize(0, 0, false);
        }

        public void Record(double now)
        {
            double elapsed = now - previous;
            bool first = previous < 0;
            previous = now;
            if (first || elapsed <= 0) return;
            while (count > 0 && (count == Capacity || ends[start] <= now - 30))
            {
                start = (start + 1) & Mask;
                --count;
            }
            int index = (start + count++) & Mask;
            ends[index] = now;
            intervals[index] = (float)(elapsed * 1000);
            if (intervals[index] > SessionMax)
            {
                SessionMax = intervals[index];
                SessionMaxAt = now;
            }
        }

        public void Summarize(double now, float budget, bool detail)
        {
            Array.Clear(Peaks, 0, Peaks.Length);
            Duration = Fps = P99 = Worst = WorstAge = 0;
            Slow = 0;
            double second = 0, total = 0;
            int recent = 0;
            for (int i = 0; i < count; ++i)
            {
                int index = (start + i) & Mask;
                float ms = intervals[index];
                double age = now - ends[index];
                total += ms;
                if (age < 1) { ++recent; second += ms; }
                int bin = 39 - (int)(age * 4);
                if (bin >= 0 && bin < 40 && ms > Peaks[bin]) Peaks[bin] = ms;
                if (!detail) continue;
                if (budget > 0 && ms > budget * 1.5f) ++Slow;
                if (ms >= Worst) { Worst = ms; WorstAge = (float)age; }
                sorted[i] = ms;
            }
            Duration = Math.Min(30, (float)(total / 1000));
            if (second >= 250) Fps = (float)(recent * 1000 / second);
            if (detail && count > 0)
            {
                Array.Sort(sorted, 0, count);
                P99 = sorted[(count * 99 + 99) / 100 - 1];
            }
        }
    }

    internal sealed class HudButton
    {
        public bool Visible { get; private set; }
        public bool Details { get; private set; }
        bool armed, held, longPress;
        double pressedAt, pending = -1;

        public void Disarm()
        {
            armed = held = longPress = false;
            pending = -1;
        }

        // Defer closing the detail view just long enough to recognize a double tap.
        public bool Step(bool down, double now)
        {
            if (!armed) { armed = !down; return false; }
            if (pending >= 0 && now - pending > .32 && !held)
            {
                Visible = false;
                pending = -1;
            }
            if (down && !held) { pressedAt = now; longPress = false; }
            if ((down || held) && !longPress && now - pressedAt >= 1)
            {
                Details = !Visible || !Details;
                Visible = longPress = true;
                pending = -1;
            }
            bool reset = false;
            if (!down && held && !longPress)
            {
                if (!Visible) { Visible = true; Details = false; }
                else if (!Details) Visible = false;
                else if (pending < 0) pending = now;
                else { pending = -1; reset = true; }
            }
            held = down;
            return reset;
        }
    }
}
#endif
