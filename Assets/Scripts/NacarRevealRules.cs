public static class NacarRevealRules
{
    public static float CardPhase(float elapsed,int index)
    {
        return UnityEngine.Mathf.Clamp01((elapsed-System.Math.Max(0,index)*.14f)/.32f);
    }

    public static float BatchDuration(int count)
    {
        return count<=0?0f:(count-1)*.14f+.32f;
    }

    public static int ClampSelection(int index,int count)
    {
        return count<=0?-1:System.Math.Max(0,System.Math.Min(count-1,index));
    }

    public static int FirstNew(System.Collections.Generic.IList<bool> duplicates)
    {
        for(int i=0;i<duplicates.Count;i++) if(!duplicates[i]) return i;
        return duplicates.Count>0?0:-1;
    }
}
