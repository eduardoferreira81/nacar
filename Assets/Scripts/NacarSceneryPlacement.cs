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

    public static Vector3 EncounterOrigin(Vector3 origin,int encounter,float[] longitudinal,float[] lateral)
    {
        if(encounter<1 || encounter>3) return origin;
        int index=encounter-1;
        if(longitudinal!=null && longitudinal.Length==3) origin.z+=longitudinal[index];
        if(lateral!=null && lateral.Length==3) origin.x+=lateral[index];
        return origin;
    }

    // One source for camera, formation and transition offsets. Fixed arenas
    // always remain at the origin even if unused route data is supplied.
    public static Vector3 EncounterOffset(bool advances,int encounter,float[] longitudinal,float[] lateral,float defaultStep)
    {
        if(!advances || encounter<1 || encounter>3) return Vector3.zero;
        int index=encounter-1;
        float z=longitudinal!=null && longitudinal.Length==3?longitudinal[index]:index*defaultStep;
        float x=lateral!=null && lateral.Length==3?lateral[index]:0f;
        return new Vector3(x,0f,z);
    }

    public static bool ValidVariation(float yaw,float scale)
    {
        return Finite(yaw) && Finite(scale) && yaw>=0f && yaw<=180f && scale>=0f && scale<=.5f;
    }

    // A local integer hash keeps placement stable without changing Unity's random state.
    private static float Sample(int seed,int index,uint salt)
    {
        unchecked
        {
            uint x=(uint)seed ^ ((uint)index*0x9E3779B9u) ^ salt;
            x^=x>>16; x*=0x7FEB352Du; x^=x>>15; x*=0x846CA68Bu; x^=x>>16;
            return (x & 0x00FFFFFFu)/16777215f*2f-1f;
        }
    }

    public static Quaternion Rotation(Vector3 rotation,int seed,int index,float yaw)
    {
        return Quaternion.Euler(rotation+Vector3.up*(Sample(seed,index,0xA341316Cu)*yaw));
    }

    public static float Scale(float scale,int seed,int index,float variation)
    {
        return scale*(1f+Sample(seed,index,0xC8013EA4u)*variation);
    }

    private static bool Finite(float value) { return !float.IsNaN(value) && !float.IsInfinity(value); }
}
