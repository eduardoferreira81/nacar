using UnityEngine;

// Positions are expressed in the arena's local coordinates.
public static class NacarSceneryPlacement
{
    public const int MaxCopies=32;

    public static bool IsValid(int count,Vector3 step)
    {
        return count>=1 && count<=MaxCopies && Finite(step.x) && Finite(step.y) && Finite(step.z) &&
            (count==1 || step.sqrMagnitude>0.0001f);
    }

    public static Vector3 Position(Vector3 origin,Vector3 step,int index)
    {
        return origin+step*index;
    }

    private static bool Finite(float value) { return !float.IsNaN(value) && !float.IsInfinity(value); }
}
