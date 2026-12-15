using UnityEngine;

// Local ground positions for the two sides of a three-navigator encounter.
public static class NacarFormation
{
    public static Vector3 Crew(int index)
    {
        int i=Mathf.Clamp(index,0,2);
        return new Vector3(-4.4f+i*2.2f,0f,-2f+i*1.35f);
    }

    public static Vector3 Enemy(int index)
    {
        int i=Mathf.Clamp(index,0,1);
        return new Vector3(.9f+i*2.9f,0f,4.2f-i*.8f);
    }
}
