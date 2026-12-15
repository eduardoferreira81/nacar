using System;
using UnityEditor;
using UnityEngine;

// Reusable straight segment. End vertices match exactly when repeated every 8 units.
public static class NacarRouteSegmentSetup
{
    const string Art="Assets/Art/Environments/Scenery";
    const string Prefab="Assets/Resources/Campaign/Scenery/TrechoTerraço.prefab";

    [MenuItem("Nácar/Cenários/Gerar trecho modular de terraço")]
    public static void BuildFromCommandLine()
    {
        GameObject root=null;
        try
        {
            EnsureFolder(Art);
            EnsureFolder("Assets/Resources/Campaign/Scenery");
            Material paving=MaterialAt("trecho-pedra",new Color(.48f,.57f,.57f));
            Material basalt=MaterialAt("trecho-basalto",new Color(.20f,.28f,.30f));
            Material brass=MaterialAt("trecho-latao",new Color(.68f,.48f,.25f));
            const string textures="Assets/Resources/Environments/Vigilia/";
            var color=AssetDatabase.LoadAssetAtPath<Texture2D>(textures+"vigilia-pearlstone-color.png");
            var normal=AssetDatabase.LoadAssetAtPath<Texture2D>(textures+"vigilia-pearlstone-normal.png");
            if(color==null || normal==null) throw new InvalidOperationException("Mapas de pedra da Vigília ausentes.");
            paving.color=Color.white; paving.SetTexture("_MainTex",color); paving.SetTexture("_BumpMap",normal);
            paving.SetFloat("_BumpScale",.55f); paving.EnableKeyword("_NORMALMAP");
            NacarSurfaceMaterials.Configure(basalt,"basalt",.70f);
            NacarSurfaceMaterials.Configure(brass,"brass",.35f);
            EditorUtility.SetDirty(paving); EditorUtility.SetDirty(basalt); EditorUtility.SetDirty(brass);
            root=new GameObject("Trecho de terraço • 8 unidades");
            AddMesh(root,"Piso contínuo",MeshAt("trecho-piso",new[]{
                new Vector3(-4,0,-4),new Vector3(-4,0,4),new Vector3(4,0,4),new Vector3(4,0,-4)
            },new[]{0,1,2,0,2,3}),paving);
            for(int side=-1;side<=1;side+=2)
            {
                var vertices=new Vector3[8];
                float[] x={4,4.08f,4.28f,4.8f}, y={0,-.22f,-.65f,-2.2f};
                for(int row=0;row<4;row++)
                {
                    vertices[row*2]=new Vector3(side*x[row],y[row],-4);
                    vertices[row*2+1]=new Vector3(side*x[row],y[row],4);
                }
                var triangles=new System.Collections.Generic.List<int>();
                for(int row=0;row<3;row++)
                {
                    int a=row*2;
                    int[] face={a,a+1,a+2,a+1,a+3,a+2};
                    if(side<0) Array.Reverse(face);
                    triangles.AddRange(face);
                }
                AddMesh(root,"Borda de basalto "+side,MeshAt("trecho-borda-"+side,vertices,triangles.ToArray()),basalt);
                var strip=GameObject.CreatePrimitive(PrimitiveType.Cube);
                strip.name="Friso lateral "+side;
                strip.transform.SetParent(root.transform,false);
                strip.transform.localPosition=new Vector3(side*3.83f,.008f,0);
                strip.transform.localScale=new Vector3(.07f,.016f,8);
                UnityEngine.Object.DestroyImmediate(strip.GetComponent<Collider>());
                strip.GetComponent<Renderer>().sharedMaterial=brass;
            }
            PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_ROUTE_SEGMENT_READY "+Prefab);
            if(Application.isBatchMode) EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); if(Application.isBatchMode) EditorApplication.Exit(1); else throw; }
        finally { if(root!=null) UnityEngine.Object.DestroyImmediate(root); }
    }

    static Mesh MeshAt(string name,Vector3[] vertices,int[] triangles)
    {
        string path=Art+"/"+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool exists=mesh!=null;
        if(!exists) mesh=new Mesh {name=name};
        mesh.Clear(); mesh.vertices=vertices; mesh.triangles=triangles;
        var uv=new Vector2[vertices.Length];
        for(int i=0;i<uv.Length;i++) uv[i]=new Vector2(vertices[i].x,vertices[i].z)*.18f;
        mesh.uv=uv; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if(exists) EditorUtility.SetDirty(mesh); else AssetDatabase.CreateAsset(mesh,path);
        return mesh;
    }

    static void AddMesh(GameObject root,string name,Mesh mesh,Material material)
    {
        var part=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        part.transform.SetParent(root.transform,false);
        part.GetComponent<MeshFilter>().sharedMesh=mesh;
        part.GetComponent<MeshRenderer>().sharedMaterial=material;
    }

    static Material MaterialAt(string name,Color color)
    {
        string path=Art+"/"+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null) { material=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(material,path); }
        material.color=color; return material;
    }

    static void EnsureFolder(string path)
    {
        if(AssetDatabase.IsValidFolder(path)) return;
        int split=path.LastIndexOf('/');
        string parent=path.Substring(0,split);
        EnsureFolder(parent); AssetDatabase.CreateFolder(parent,path.Substring(split+1));
    }
}
