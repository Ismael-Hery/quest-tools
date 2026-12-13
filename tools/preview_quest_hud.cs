// Run via Unity Pipeline in Edit Mode. Render a silent, synthetic sample on an isolated layer.
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
if (Application.isPlaying || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
    throw new InvalidOperationException("Run in Edit Mode with graphics enabled.");
var root = Path.GetFullPath("../Builds/previews/hud-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(root);
var temporary = EditorSceneManager.NewPreviewScene();
var previous = RenderTexture.active;
var rt = RenderTexture.GetTemporary(1280, 960, 24, RenderTextureFormat.ARGB32);
var pixels = new Texture2D(1280, 960, TextureFormat.RGB24, false);
try
{
    var go = new GameObject("Test eye");
    SceneManager.MoveGameObjectToScene(go, temporary);
    var cam = go.AddComponent<Camera>();
    cam.enabled = false;
    cam.scene = temporary;
    cam.targetTexture = rt;
    cam.clearFlags = CameraClearFlags.SolidColor;
    cam.backgroundColor = new Color(.14f, .43f, .53f);
    cam.fieldOfView = 60;
    var asm = Assembly.Load("QuestPerformance");
    var data = asm.GetType("QuestPerformance.FrameWindow", true);
    var panel = asm.GetType("QuestPerformance.HudPanel", true);
    var window = Activator.CreateInstance(data);
    var record = data.GetMethod("Record");
    double time = 0;
    for (int i = 0; i < 2158; i++)
    {
        time += i == 1940 ? .042 : 1.0 / 72;
        record.Invoke(window, new object[]{time});
    }
    data.GetMethod("Summarize").Invoke(window, new object[]{time, 1000f/72, true});
    var hud = (Component)panel.GetMethod("Create").Invoke(null, new object[]{cam});
    hud.gameObject.SetActive(true);
    foreach (string mode in new[]{"compact","detail","fallback"})
    {
        bool missing = mode == "fallback";
        panel.GetMethod("Show").Invoke(hud, new object[]{window, mode!="compact",
            missing ? 120f : 72f, missing, missing ? 120 : 72, false,
            missing ? -1f : 9.2f, missing ? -1f : 6.4f, false});
        Canvas.ForceUpdateCanvases();
        var renderer = hud.GetComponent<CanvasRenderer>();
        if (!renderer || !renderer.GetMesh() || renderer.GetMesh().vertexCount < 4)
            throw new InvalidOperationException("No HUD background mesh.");
        cam.Render();
        RenderTexture.active = rt;
        pixels.ReadPixels(new Rect(0,0,1280,960),0,0);
        pixels.Apply();
        File.WriteAllBytes(Path.Combine(root,mode+".png"),pixels.EncodeToPNG());
    }
    cam.targetTexture = null;
}
finally
{
    EditorSceneManager.ClosePreviewScene(temporary);
    RenderTexture.active = previous;
    RenderTexture.ReleaseTemporary(rt);
    UnityEngine.Object.DestroyImmediate(pixels);
}
return root;
