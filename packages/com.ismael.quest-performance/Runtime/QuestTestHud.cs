#if UNITY_EDITOR || (UNITY_ANDROID && QUEST_TEST_HUD)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using UnityEngine.Scripting;
using Provider = UnityEngine.XR.Provider.XRStats;

[assembly: AlwaysLinkAssembly]

namespace QuestPerformance
{
    // Override before the first scene starts if a project already uses left Y.
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class HudSettings
    {
        public static Vector3 Position = new(-.34f, .29f, 1.35f);
        public static System.Func<bool> ToggleHeld;
        public static string ButtonLabel = "Y";

        public static void Mark(string label) =>
            Debug.Log($"[QuestTestHud] {Time.realtimeSinceStartupAsDouble:F2} s | {label}");
    }

    [DefaultExecutionOrder(900)]
    internal sealed class QuestTestHud : MonoBehaviour
    {
        const string Marker = "QuestTestHud/1.0.0";
        readonly FrameWindow frames = new();
        readonly HudButton button = new();
        readonly List<XRDisplaySubsystem> displays = new();
        XRDisplaySubsystem display;
        InputDevice left;
        Camera eye;
        HudPanel panel;
        int hz, samplesGpu, samplesCpu;
        bool warp, suspended, active, paused;
        double nextRefresh, nextProbe, clearedUntil;
        float sumGpu, sumCpu;

#if UNITY_ANDROID && QUEST_TEST_HUD && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartHud()
        {
            var root = new GameObject(Marker);
            DontDestroyOnLoad(root);
            root.AddComponent<QuestTestHud>();
            Debug.Log(Marker + " ready. " + HudSettings.ButtonLabel + ": toggle, hold: details, double tap: reset.");
        }
#endif

        void OnEnable() => SceneManager.activeSceneChanged += ChangeScene;
        void OnDisable()
        {
            SceneManager.activeSceneChanged -= ChangeScene;
            Report(SceneManager.GetActiveScene());
            if (panel) Destroy(panel.transform.parent.gameObject);
        }

        void ChangeScene(Scene previous, Scene next)
        {
            Report(previous);
            StopSegment();
            frames.Clear(true);
            if (panel) Destroy(panel.transform.parent.gameObject);
            eye = null;
        }

        void Report(Scene scene)
        {
            if (frames.SessionMax > 0)
                Debug.Log($"[{Marker}] {scene.name} peak Unity interval {frames.SessionMax:F1} ms at uptime {frames.SessionMaxAt:F2} s");
        }

        void OnApplicationPause(bool paused)
        {
            suspended = paused;
            if (paused) { Report(SceneManager.GetActiveScene()); StopSegment(); }
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) StopSegment();
        }

        void StopSegment()
        {
            if (panel) panel.gameObject.SetActive(false);
            button.Disarm();
            if (active) frames.Clear();
            active = false;
            nextProbe = nextRefresh = clearedUntil = 0;
            ClearTimes();
        }

        void ClearTimes()
        {
            samplesCpu = samplesGpu = 0;
            sumGpu = sumCpu = 0;
        }

        void Probe()
        {
            if (display == null || !display.running)
            {
                display = null;
                SubsystemManager.GetSubsystems(displays);
                foreach (var candidate in displays)
                    if (candidate.running) { display = candidate; break; }
            }
            if (!eye || !eye.isActiveAndEnabled)
            {
                var rig = FindAnyObjectByType<OVRCameraRig>();
                eye = rig ? rig.leftEyeCamera : Camera.main;
                if (!eye) eye = Camera.main;
            }
            int rate = 0;
            if (display != null && display.TryGetDisplayRefreshRate(out float actual) && actual > 0)
                rate = Mathf.RoundToInt(actual);
            else if (OVRManager.display != null)
                rate = Mathf.RoundToInt(OVRManager.display.displayFrequency);
            bool appWarp = OVRManager.GetSpaceWarp();
            if (hz != rate || warp != appWarp)
            {
                frames.Clear();
                ClearTimes();
                hz = rate;
                warp = appWarp;
            }
        }

        bool ReadToggle()
        {
            if (HudSettings.ToggleHeld != null) return HudSettings.ToggleHeld();
            if (!left.isValid) left = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            if (left.TryGetFeatureValue(CommonUsages.secondaryButton, out bool y)) return y;
            return OVRManager.instance && OVRInput.Get(OVRInput.RawButton.Y, OVRInput.Controller.LTouch);
        }

        void LateUpdate()
        {
            if (suspended || !Application.isFocused ||
                (OVRManager.instance && (!OVRManager.hasVrFocus || !OVRManager.hasInputFocus)))
            {
                if (active) StopSegment();
                return;
            }
            double now = Time.realtimeSinceStartupAsDouble;
            if (now >= nextProbe)
            {
                Probe();
                nextProbe = now + .5;
            }
            if (display == null || !display.running || !eye || !eye.isActiveAndEnabled)
            {
                if (active) StopSegment();
                return;
            }
            // Warm up the UI before the first sample, so opening it need not build the hierarchy.
            if (!panel) panel = HudPanel.Create(eye);
            active = true;
            if (paused != (Time.timeScale == 0))
            {
                paused = !paused;
                frames.Clear();
                ClearTimes();
            }
            if (!paused) frames.Record(now);
            bool wasDetailed = button.Details;
            if (button.Step(ReadToggle(), now))
            {
                frames.Clear(true);
                clearedUntil = now + 1;
                ClearTimes();
                nextRefresh = 0;
            }
            if (!button.Visible)
            {
                if (panel && panel.gameObject.activeSelf) panel.gameObject.SetActive(false);
                ClearTimes();
                return;
            }
            if (!panel.gameObject.activeSelf || button.Details != wasDetailed)
            {
                panel.gameObject.SetActive(true);
                nextRefresh = 0;
            }
            if (display.TryGetAppGPUTimeLastFrame(out float gpu) && gpu > 0 && gpu < 1)
            {
                sumGpu += gpu * 1000;
                ++samplesGpu;
            }
            // OpenXR 1.19 raw perfmetrics.* values use ms, unlike the GPU subsystem API.
            if (button.Details && Provider.TryGetStat(display, "perfmetrics.appcputime", out float cpu) && cpu > 0)
            {
                sumCpu += cpu;
                ++samplesCpu;
            }
            if (now < nextRefresh) return;
            nextRefresh = now + .25;
            frames.Summarize(now, hz > 0 ? (warp ? 2000f : 1000f) / hz : 0, button.Details);
            float fps = OVRManager.display?.appFramerate ?? 0;
            panel.Show(frames, button.Details, fps > 0 ? fps : frames.Fps, !(fps > 0), hz, warp,
                samplesGpu == 0 ? -1 : sumGpu / samplesGpu, samplesCpu == 0 ? -1 : sumCpu / samplesCpu,
                now < clearedUntil);
            ClearTimes();
        }
    }
}
#endif
