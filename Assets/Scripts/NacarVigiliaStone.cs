using System.Collections.Generic;
using UnityEngine;

// World-space mineral sampling keeps the flagstone grain consistent across
// imported FBX groups and avoids visible texture seams on the continuous route.
public sealed class NacarVigiliaStone : MonoBehaviour
{
    private readonly List<Material> owned=new List<Material>();
    public static void Apply(Transform root)
    {
        if(root!=null) root.gameObject.AddComponent<NacarVigiliaStone>().Initialize();
    }
    private void Initialize()
    {
        var shader=Resources.Load<Shader>("NacarVigiliaStone");
        if(shader==null || !shader.isSupported) return;
        var mineral=Resources.Load<Texture2D>("Environments/Vigilia/vigilia-pearlstone-color");
        var relief=Resources.Load<Texture2D>("Environments/Vigilia/vigilia-pearlstone-normal");
        if(mineral==null || relief==null) return;
        var copies=new Dictionary<Material,Material>();
        foreach(var renderer in GetComponentsInChildren<Renderer>(true))
        {
            var slots=renderer.sharedMaterials;
            bool changed=false;
            for(int i=0;i<slots.Length;i++)
            {
                var source=slots[i];
                if(source==null || !(source.name.StartsWith("Vigilia • Courtyard",System.StringComparison.OrdinalIgnoreCase) ||
                    source.name.StartsWith("vigilia-courtyard",System.StringComparison.OrdinalIgnoreCase))) continue;
                if(!copies.TryGetValue(source,out var copy))
                {
                    copy=new Material(shader);
                    copy.name=source.name+" mineral";
                    copy.SetTexture("_MainTex",mineral);
                    copy.SetTexture("_BumpMap",relief);
                    copy.SetColor("_Color",source.color);
                    copies.Add(source,copy); owned.Add(copy);
                }
                slots[i]=copy; changed=true;
            }
            if(changed) renderer.sharedMaterials=slots;
        }
    }
    private void OnDestroy()
    {
        foreach(var material in owned) if(material!=null) Destroy(material);
    }
}
