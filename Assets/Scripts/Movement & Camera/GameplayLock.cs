using UnityEngine;

public static class GameplayLock
{
    public static bool IsLocked { get; private set; }
    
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
}
