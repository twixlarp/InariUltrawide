using System;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

[BepInPlugin("local.inari.ultrawide", "INARI Ultrawide", "0.5.0")]
public class Plugin : BaseUnityPlugin
{
    static BepInEx.Logging.ManualLogSource log;
    static float nextCheck;

    void Awake()
    {
        log = Logger;

        // The game derives both the camera area and the black bars from this one method.
        var type = Type.GetType("ScreenAspectEnforcer, Inari.Runtime");
        var method = type == null ? null : AccessTools.Method(type, "ComputeViewport");
        if (method == null)
            log.LogError("ComputeViewport not found. Did the game update?");
        else
        {
            new Harmony("local.inari.ultrawide").Patch(method,
                postfix: new HarmonyMethod(typeof(Plugin), nameof(FullScreen)));
            log.LogInfo("Patched ComputeViewport");
        }

        RenderPipelineManager.beginCameraRendering += Check;
    }

    static void FullScreen(ref Rect __result) => __result = new Rect(0, 0, 1, 1);

    static void Check(ScriptableRenderContext context, Camera cam)
    {
        if (Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + 1f;

        int w = Display.main.systemWidth, h = Display.main.systemHeight;
        if (Screen.width != w || Screen.height != h)
            Screen.SetResolution(w, h, FullScreenMode.FullScreenWindow);

        // Make menus and HUD scale by whichever side fits, so nothing is cut off.
        var scalerType = Type.GetType("UnityEngine.UI.CanvasScaler, UnityEngine.UI");
        if (scalerType == null) return;
        var mode = scalerType.GetProperty("screenMatchMode");
        var expand = Enum.ToObject(mode.PropertyType, 1); // 1 = Expand
        foreach (var scaler in Resources.FindObjectsOfTypeAll(scalerType))
            if (!mode.GetValue(scaler).Equals(expand))
                mode.SetValue(scaler, expand);
    }
}
