#if UNITY_EDITOR || (UNITY_ANDROID && QUEST_TEST_HUD)
using UnityEngine;
using UnityEngine.UI;

namespace QuestPerformance
{
    // One background mesh, one font atlas. No raycaster, event system or extra camera.
    [ExecuteAlways, RequireComponent(typeof(CanvasRenderer))]
    internal sealed class HudPanel : Graphic
    {
        static readonly Color32 Paper = new(239, 248, 253, 255);
        static readonly Color32 Muted = new(173, 194, 210, 255);
        static readonly Color32 Mint = new(80, 234, 189, 255);
        static readonly Color32 Amber = new(255, 195, 91, 255);
        static readonly Color32 Red = new(255, 119, 106, 255);
        static readonly Color32 Base = new(10, 21, 33, 234);
        static readonly Color32 Track = new(53, 74, 91, 255);
        static readonly string[] Digits = MakeDigits();
        static readonly string[] Ms = System.Array.ConvertAll(Digits, n => n + " ms");
        static readonly string[] Span = new string[31], Age = new string[31];
        const int Width = 480;
        int previousHz = -1;
        bool previousWarp;
        string resetLabel;
        readonly RectTransform[] bars = new RectTransform[40];
        Text fps, target, gpu, budget, state, span, cpu, p99, worst, age, slow, reset;
        RectTransform fill, tick;
        Font font;
        GameObject detail;

        public static HudPanel Create(Camera camera)
        {
            var root = new GameObject("Quest test HUD", typeof(RectTransform), typeof(Canvas));
            root.SetActive(false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            canvas.sortingOrder = 32000;
            var t = (RectTransform)root.transform;
            t.SetParent(camera.transform, false);
            t.localPosition = HudSettings.Position;
            t.localRotation = Quaternion.LookRotation(t.localPosition);
            t.localScale = Vector3.one * .00112f;
            var card = new GameObject("Panel", typeof(RectTransform));
            card.transform.SetParent(t, false);
            var panel = card.AddComponent<HudPanel>();
            panel.raycastTarget = false;
            panel.color = Base;
            panel.Build();
            card.SetActive(false);
            root.SetActive(true);
            return panel;
        }

        static string[] MakeDigits()
        {
            // Cache formatted values once. Cap display, never the collected intervals.
            var values = new string[2002];
            for (int i = 0; i <= 1000; ++i)
            {
                values[i] = i.ToString();
                values[1001 + i] = (i / 10) + "," + (i % 10);
            }
            return values;
        }

        static string Milliseconds(float n) => n > 1000 ? ">1000 ms" :
            Ms[n < 100 ? 1001 + Mathf.RoundToInt(n * 10) : Mathf.RoundToInt(n)];

        static string Value(float n, bool tenths = false)
        {
            if (!(n >= 0)) return "—";
            if (n > 1000) return ">1000";
            if (tenths && n < 100) return Digits[1001 + Mathf.RoundToInt(n * 10)];
            return Digits[Mathf.RoundToInt(n)];
        }

        RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
        {
            var t = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            t.SetParent(parent, false);
            t.anchorMin = t.anchorMax = t.pivot = Vector2.up;
            t.anchoredPosition = new Vector2(x, -y);
            t.sizeDelta = new Vector2(w, h);
            return t;
        }

        RectTransform Block(int x, int y, int w, int h, Color32 tint)
        {
            var t = Box(transform, "Meter", x, y, w, h);
            var image = t.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.color = tint;
            return t;
        }

        Text Label(int x, int y, int w, int size, string message, Color32 tint,
            bool right = false, bool bold = false, Transform parent = null)
        {
            var t = Box(parent ? parent : transform, "Label", x, y, w, size * 1.45f);
            var text = t.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.alignment = right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.supportRichText = false;
            text.color = tint;
            text.text = message;
            return text;
        }

        void Build()
        {
            for (int i = 0; i <= 30; ++i)
            {
                Span[i] = "BILAN   /   " + i + " s";
                Age[i] = "Pic il y a " + i + " s";
            }
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            rectTransform.sizeDelta = new Vector2(Width, 218);
            Block(24, 132, 432, 6, Track);
            fill = Block(24, 132, 1, 6, Mint);
            tick = Block(24, 174, 320, 2, Track);
            for (int i = 0; i < bars.Length; ++i)
            {
                bars[i] = Block(24 + i * 8, 197, 6, 1, Mint);
                bars[i].pivot = Vector2.zero;
            }
            fps = Label(18, 0, 119, 62, "—", Paper, false, true);
            Label(138, 32, 75, 28, "FPS", Muted, false, true);
            target = Label(220, 9, 235, 27, "", Paper, true);
            state = Label(210, 48, 245, 23, "", Mint, true, true);
            Label(24, 85, 72, 26, "GPU", Muted);
            gpu = Label(92, 80, 100, 32, "", Paper, true, true);
            Label(202, 85, 50, 26, "ms", Muted);
            budget = Label(270, 85, 186, 26, "", Muted, true);
            Label(348, 154, 108, 24, "10 s", Muted, true);
            detail = Box(transform, "Last 30 seconds", 0, 214, Width, 263).gameObject;
            span = Label(24, 0, 432, 24, "", Mint, false, true, detail.transform);
            cpu = Row(40, "CPU appli");
            p99 = Row(81, "99 % sous");
            slow = Row(122, "Images lentes");
            worst = Row(163, "Pic le plus long");
            age = Label(24, 204, 220, 22, "", Muted, false, false, detail.transform);
            resetLabel = HudSettings.ButtonLabel + " × 2   Effacer";
            reset = Label(240, 204, 216, 22, resetLabel, Muted, true, false, detail.transform);
            detail.SetActive(false);
        }

        Text Row(int y, string title)
        {
            Label(24, y, 275, 26, title, Muted, false, false, detail.transform);
            return Label(286, y, 170, 27, "", Paper, true, true, detail.transform);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            // Rounded corners on the compact and expanded cards.
            mesh.Clear();
            Rect r = rectTransform.rect;
            mesh.AddVert(Vector3.zero, color, Vector2.zero);
            for (int i = 0; i < 4; ++i)
            {
                float x = i == 0 || i == 3 ? r.xMax - 23 : r.xMin + 23;
                float y = i < 2 ? r.yMax - 23 : r.yMin + 23;
                for (int j = 0; j <= 6; ++j)
                {
                    float a = (i + j / 6f) * Mathf.PI * .5f;
                    mesh.AddVert(new Vector3(x + Mathf.Cos(a) * 23, y + Mathf.Sin(a) * 23), color, Vector2.zero);
                }
            }
            for (int i = 1; i <= 28; i++) mesh.AddTriangle(0, i % 28 + 1, i);
        }

        static Color32 Load(float ratio) => ratio > 1 ? Red : ratio >= .8f ? Amber : Mint;

        public void Show(FrameWindow window, bool expanded, float rate, bool estimated,
            int hz, bool warp, float gpuMs, float cpuMs, bool cleared)
        {
            if (expanded != detail.activeSelf)
            {
                rectTransform.sizeDelta = new Vector2(Width, expanded ? 470 : 218);
                detail.SetActive(expanded);
            }
            float goal = warp ? hz / 2f : hz;
            float limit = goal > 0 ? 1000 / goal : 0;
            fps.text = rate > 0 ? Value(rate) : "—";
            fps.color = goal <= 0 || rate <= 0 ? Paper : rate < goal * .9f ? Red : rate < goal - 1 ? Amber : Mint;
            if (previousHz != hz || previousWarp != warp)
            {
                previousHz = hz;
                previousWarp = warp;
                target.text = hz == 0 ? "Hz inconnus" : warp ? Value(goal) + " / " + Value(hz) + " Hz" : "Cible  " + Value(hz) + " Hz";
                budget.text = limit > 0 ? "sur " + Value(limit, true) + " ms" : "—";
            }
            bool low = rate > 0 && rate < goal - 1;
            bool spike = false;
            gpu.text = gpuMs > 0 ? Value(gpuMs, true) : "—";
            float load = limit > 0 && gpuMs > 0 ? gpuMs / limit : 0;
            fill.sizeDelta = new Vector2(432 * Mathf.Clamp01(load), 6);
            fill.GetComponent<Image>().color = Load(load);
            tick.gameObject.SetActive(limit > 0);
            for (int i = 0; i < bars.Length; ++i)
            {
                float ms = window.Peaks[i];
                float ratio = limit > 0 ? ms / limit : ms / 16;
                if (limit > 0 && ratio > 1.5f) spike = true;
                bars[i].sizeDelta = new Vector2(6, Mathf.Min(46, 23 * ratio));
                bars[i].GetComponent<Image>().color = limit <= 0 ? Muted : ratio > 1.5f ? Red : ratio > 1.12f ? Amber : Mint;
            }
            state.text = estimated ? (warp ? "AppSW · estimé" : "Estimé Unity") :
                warp ? "AppSW" : hz == 0 ? "Appli" : low ? "Sous la cible" : spike ? "Pic récent" : "Cible tenue";
            state.color = low || spike ? Amber : Muted;
            if (!expanded) return;
            span.text = Span[Mathf.RoundToInt(window.Duration)];
            cpu.text = cpuMs > 0 ? Milliseconds(cpuMs) : "—";
            p99.text = window.Duration > 0 ? Milliseconds(window.P99) : "—";
            slow.text = limit > 0 ? Value(window.Slow) : "—";
            slow.color = window.Slow > 0 ? Amber : Paper;
            worst.text = window.Duration > 0 ? Milliseconds(window.Worst) : "—";
            age.text = window.Duration > 0 ? Age[Mathf.Clamp(Mathf.RoundToInt(window.WorstAge), 0, 30)] : "";
            reset.text = cleared ? "Bilan effacé" : resetLabel;
        }
    }
}
#endif
