using System;
using HarmonyLib;
using Rewired;

namespace SP2FreeCamera
{
    [HarmonyPatch(typeof(ControllerMap), nameof(ControllerMap.ToXmlString))]
    internal static class KeyboardMapSerializationPatches
    {
        // Rewired saves the live controller map. Serialize the original keyboard
        // state and reapply camera capture as soon as serialization ends.
        [HarmonyPrefix]
        private static void RestoreBindings(ControllerMap __instance, out IDisposable __state)
        {
            __state = FreeCameraRuntime.Instance?.RestoreKeyboardBindingsForSerialization(__instance);
        }

        [HarmonyFinalizer]
        private static void RecaptureBindings(IDisposable __state)
        {
            __state?.Dispose();
        }
    }
}
