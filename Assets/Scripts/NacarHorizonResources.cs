using System.Collections.Generic;
using UnityEngine;

// Owns the meshes and materials generated for one runtime horizon.
public sealed class NacarHorizonResources : MonoBehaviour
{
    public readonly List<Object> owned=new List<Object>();

    private void OnDestroy()
    {
        foreach(Object item in owned) if(item!=null) Destroy(item);
    }
}
