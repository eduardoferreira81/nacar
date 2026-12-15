using System;
using UnityEditor;
using UnityEngine;

public static class NacarSceneryModuleSetup
{
    const string Folder="Assets/Resources/Campaign/Scenery";
    const string Art="Assets/Art/Environments/Scenery";
    static Material stone, brass, glass;
    static Mesh crystal;

    [MenuItem("Nácar/Cenários/Gerar módulos das Agulhas")]
    public static void BuildFromCommandLine()
    {
        try
        {
            EnsureFolder(Folder);
            EnsureFolder(Art);
            stone=MaterialAt("basalto",new Color(.24f,.32f,.36f),.18f,false);
            brass=MaterialAt("latão",new Color(.72f,.49f,.24f),.75f,false);
            glass=MaterialAt("vidro-marinho",new Color(.24f,.77f,.82f),.4f,true);
            crystal=AssetDatabase.LoadAssetAtPath<Mesh>(Art+"/cristal.asset");
            if(crystal==null)
            {
                crystal=new Mesh { name="Cristal bipiramidal" };
                crystal.vertices=new[]{new Vector3(0,1,0),new Vector3(0,-1,0),
                    new Vector3(1,0,0),new Vector3(0,0,1),new Vector3(-1,0,0),new Vector3(0,0,-1)};
                crystal.triangles=new[]{0,3,2,0,4,3,0,5,4,0,2,5,1,2,3,1,3,4,1,4,5,1,5,2};
                crystal.RecalculateNormals(); crystal.RecalculateBounds();
                AssetDatabase.CreateAsset(crystal,Art+"/cristal.asset");
            }
            var root=new GameObject("Marco das Agulhas");
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.14f,0),new Vector3(1.05f,.14f,1.05f),stone);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.36f,0),new Vector3(.78f,.08f,.78f),brass);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,1.15f,0),new Vector3(.44f,.75f,.44f),stone);
            for(int i=0;i<3;i++)
            {
                float a=i*Mathf.PI*2/3;
                Gem(root,new Vector3(Mathf.Cos(a)*.35f,2.4f+i*.13f,Mathf.Sin(a)*.35f),
                    new Vector3(.19f,.78f+i*.12f,.19f),glass);
            }
            Save(root,"AgulhaCristalina");
            root=new GameObject("Arco quebrado das Agulhas");
            for(int side=-1;side<=1;side+=2)
            {
                Part(root,PrimitiveType.Cylinder,new Vector3(side*1.4f,.18f,0),new Vector3(.58f,.18f,.58f),stone);
                Part(root,PrimitiveType.Cylinder,new Vector3(side*1.4f,1.25f,0),new Vector3(.29f,1.05f,.29f),stone);
                Part(root,PrimitiveType.Cylinder,new Vector3(side*1.4f,2.25f,0),new Vector3(.4f,.09f,.4f),brass);
                for(int i=0;i<(side<0?5:3);i++)
                {
                    float a=i*.18f, b=(i+1)*.18f;
                    var p=new Vector3(side*1.4f*Mathf.Cos(a),2.3f+1.4f*Mathf.Sin(a),0);
                    var q=new Vector3(side*1.4f*Mathf.Cos(b),2.3f+1.4f*Mathf.Sin(b),0);
                    var part=Part(root,PrimitiveType.Cube,(p+q)*.5f,new Vector3(.38f,(q-p).magnitude+.05f,.44f),stone);
                    part.transform.rotation=Quaternion.FromToRotation(Vector3.up,q-p);
                }
            }
            Gem(root,new Vector3(-1.4f,2.65f,0),new Vector3(.16f,.4f,.16f),glass);
            Save(root,"ArcoQuebrado");
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_SCENERY_MODULES_READY");
            if(Application.isBatchMode) EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); if(Application.isBatchMode) EditorApplication.Exit(1); else throw; }
    }

    static void EnsureFolder(string path)
    {
        if(AssetDatabase.IsValidFolder(path)) return;
        int split=path.LastIndexOf('/');
        string parent=path.Substring(0,split);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent,path.Substring(split+1));
    }
    static Material MaterialAt(string name,Color color,float metallic,bool emission)
    {
        string path=Art+"/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null) { m=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m,path); }
        m.color=color; m.SetFloat("_Metallic",metallic); m.SetFloat("_Glossiness",.48f);
        if(emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*.25f); }
        EditorUtility.SetDirty(m); return m;
    }
    static GameObject Part(GameObject root,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
    {
        var obj=GameObject.CreatePrimitive(type);
        obj.transform.SetParent(root.transform,false); obj.transform.localPosition=pos; obj.transform.localScale=scale;
        UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial=mat; return obj;
    }
    static void Gem(GameObject root,Vector3 pos,Vector3 scale,Material mat)
    {
        var obj=new GameObject("Cristal",typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(root.transform,false); obj.transform.localPosition=pos; obj.transform.localScale=scale;
        obj.GetComponent<MeshFilter>().sharedMesh=crystal; obj.GetComponent<MeshRenderer>().sharedMaterial=mat;
    }
    static void Save(GameObject root,string name)
    {
        PrefabUtility.SaveAsPrefabAsset(root,Folder+"/"+name+".prefab");
        UnityEngine.Object.DestroyImmediate(root);
    }
}
