using UnityEngine;

public static class GameplayLock
{
    public static bool IsLocked { get; private set; }
    public static Transform Focus { get; private set; }
    public static Transform PlayerPosition { get; private set; }

    public static bool TryLock(Transform focus, Transform playerPosition = null)
    {
        if (IsLocked) return false;
        IsLocked = true;
        Focus = focus;
        PlayerPosition = playerPosition;
        return true;
    }

    public static void Unlock()
    {
        IsLocked = false;
        Focus = null;
        PlayerPosition = null;
    }
}
