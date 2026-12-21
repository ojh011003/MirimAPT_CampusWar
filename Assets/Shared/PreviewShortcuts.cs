using UnityEngine.InputSystem;

// Define MIRIM_DISABLE_PREVIEW_SHORTCUTS for builds without preview controls.
// Resident calls and lift selection are gameplay controls and remain available.
internal static class PreviewShortcuts
{
#if MIRIM_DISABLE_PREVIEW_SHORTCUTS
    public static bool StartOpening(Keyboard keys) => false;
    public static bool StopOpening(Keyboard keys) => false;
    public static bool ToggleWeather(Keyboard keys) => false;
#else
    public static bool StartOpening(Keyboard keys) =>
        keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame;
    public static bool StopOpening(Keyboard keys) => keys.backspaceKey.wasPressedThisFrame;
    public static bool ToggleWeather(Keyboard keys) => keys != null && keys.f8Key.wasPressedThisFrame;
#endif
}
