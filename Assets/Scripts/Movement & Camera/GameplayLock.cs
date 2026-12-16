using UnityEngine;

public static class GameplayLock
{
    public static bool IsLocked { get; private set; }
    public static bool CardGameInputLocked { get; private set; } = false;
    public static bool CardGameResolutionLocked { get; private set; } = false;
    
    public static Transform GoalCamPosition { get; private set; }

    public static bool TryLock(Transform goalCamPosition = null)
    {
        if (IsLocked) return false;
        IsLocked = true;
        GoalCamPosition = goalCamPosition;
        return true;
    }

    public static void Unlock()
    {
        IsLocked = false;
        GoalCamPosition =  null;
    }

    public static void LockCardGameInput()
    {
        CardGameInputLocked = true;
    }
    public static void UnlockCardGameInput()
    {
        CardGameInputLocked = false;
    }
    
    public static void UnlockCardGameResolution()
    {
        CardGameResolutionLocked = false;
    }
    
    public static void LockCardGameResolution()
    {
        CardGameResolutionLocked = true;
    }
}
