using System.Collections.Generic;
using UnityEngine;

// Runtime copies keep imported FBX materials intact and are shared by all actors.
public static class NacarCharacterSurfaces
{
    private static readonly Dictionary<Material,Material> Copies=new Dictionary<Material,Material>();

    public static string Surface(string name)
    {
        string n=(name??string.Empty).ToLowerInvariant();
        if(n.Contains("skin") || n.Contains("face") || n.Contains("eye") || n.Contains("iris") || n.Contains("hair") || n.Contains("magic")) return null;
        if(n.Contains("leather") || n.Contains("satchel") || n.Contains("hide") || n.Contains("binding")) return "leather";
        if(n.Contains("gold") || n.Contains("brass") || n.Contains("bronze") || n.Contains("steel") || n.Contains("iron") || n.Contains("copper") || n.Contains("metal") || n.Contains("hardware")) return "brass";
        if(n.Contains("cloth") || n.Contains("coat") || n.Contains("mantle") || n.Contains("sail") || n.Contains("linen") || n.Contains("sash") || n.Contains("trousers")) return "cloth";
        if(n.Contains("shell") || n.Contains("nacre") || n.Contains("pearl") || n.Contains("glass") || n.Contains("crystal")) return "enamel";
        if(n.Contains("basalt") || n.Contains("rock")) return "basalt";
        return null;
    }

    public static void Apply(Transform root)
    {
        if(root==null) return;
        foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var skin=renderer as SkinnedMeshRenderer;
            var filter=renderer.GetComponent<MeshFilter>();
            Mesh mesh=skin!=null?skin.sharedMesh:filter!=null?filter.sharedMesh:null;
            // Imported models without UVs retain their authored material.
            if(mesh==null || !mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)) continue;
            var materials=renderer.sharedMaterials;
            bool changed=false;
            for(int i=0;i<materials.Length;i++)
            {
                var source=materials[i];
                if(source==null || source.shader==null || source.shader.name!="Standard" || source.mainTexture!=null) continue;
                string surface=Surface(source.name);
                if(surface==null) continue;
                if(!Copies.TryGetValue(source,out var copy) || copy==null)
                {
                    var color=Resources.Load<Texture2D>("Environments/Surfaces/"+surface+"-color");
                    var normal=Resources.Load<Texture2D>("Environments/Surfaces/"+surface+"-normal");
                    if(color==null || normal==null) continue;
                    copy=new Material(source) { name=source.name+" · superfície" };
                    copy.SetTexture("_MainTex",color);
                    copy.SetTexture("_BumpMap",normal);
                    copy.SetFloat("_BumpScale",surface=="cloth"?.45f:.32f);
                    copy.EnableKeyword("_NORMALMAP");
                    Copies[source]=copy;
                }
                materials[i]=copy; changed=true;
            }
            if(changed) renderer.sharedMaterials=materials;
        }
    }
}
