using UnityEngine;

// Extra touch buttons that the CF2 rig does not provide (use item, shield).
public static class MobileInput
{
    public static bool useHeld;
    public static int useDownFrame = -1, useUpFrame = -1, shieldFrame = -1;
    public static bool Use => useHeld || Time.frameCount == useDownFrame;
    public static bool UseDown => Time.frameCount == useDownFrame;
    public static bool UseUp => Time.frameCount == useUpFrame;
    public static bool ShieldDown => Time.frameCount == shieldFrame;
    public static void Reset() { useHeld = false; useDownFrame = useUpFrame = shieldFrame = -1; }
}
