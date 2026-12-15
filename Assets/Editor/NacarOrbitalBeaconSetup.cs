using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarOrbitalBeaconSetup
{
    const string Folder="Assets/Resources/Campaign/Scenery";
    const string Art="Assets/Art/Environments/Scenery";

    public static void BuildFromCommandLine()
    {
        GameObject root=null;
        try
        {
            var stone=MaterialAt("orbital-stone",new Color(.39f,.43f,.42f),.12f,false);
            var brass=MaterialAt("orbital-brass",new Color(.70f,.48f,.23f),.72f,false);
            var glass=MaterialAt("orbital-glass",new Color(.28f,.78f,.68f),.24f,true);
            root=new GameObject("Marco orbital");
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.10f,0),new Vector3(.72f,.10f,.72f),stone);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.22f,0),new Vector3(.62f,.035f,.62f),brass);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.64f,0),new Vector3(.37f,.39f,.37f),stone);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,1.04f,0),new Vector3(.47f,.055f,.47f),brass);
            for(int i=0;i<8;i++)
            {
                float a=i*Mathf.PI/4f;
                var p=new Vector3(Mathf.Cos(a)*.36f,.65f,Mathf.Sin(a)*.36f);
                Part(root,PrimitiveType.Cube,p,new Vector3(.045f,.55f,.045f),brass);
            }
            Part(root,PrimitiveType.Sphere,new Vector3(0,1.47f,0),new Vector3(.34f,.56f,.34f),glass);
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6f, b=(i+1)*Mathf.PI/6f;
                var p=new Vector3(.49f*Mathf.Cos(a),1.47f+.49f*Mathf.Sin(a),0);
                var q=new Vector3(.49f*Mathf.Cos(b),1.47f+.49f*Mathf.Sin(b),0);
                var rod=Part(root,PrimitiveType.Cylinder,(p+q)*.5f,new Vector3(.045f,(q-p).magnitude*.5f,.045f),brass);
                rod.transform.localRotation=Quaternion.FromToRotation(Vector3.up,q-p);
            }
            // One renderer per material keeps repeated scenery inexpensive on mobile.
            foreach(var material in new[]{stone,brass,glass}) Combine(root,material);
            PrefabUtility.SaveAsPrefabAsset(root,Folder+"/MarcoOrbital.prefab");
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_ORBITAL_BEACON_READY");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(root!=null) UnityEngine.Object.DestroyImmediate(root); }
    }

    static Material MaterialAt(string name,Color color,float metallic,bool emission)
    {
        string path=Art+"/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null) { m=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m,path); }
        m.name=name; m.color=color; m.SetFloat("_Metallic",metallic); m.SetFloat("_Glossiness",.55f);
        if(emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*.22f); }
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Part(GameObject root,PrimitiveType type,Vector3 pos,Vector3 scale,Material material)
    {
        var obj=GameObject.CreatePrimitive(type);
        obj.transform.SetParent(root.transform,false);
        obj.transform.localPosition=pos; obj.transform.localScale=scale;
        UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial=material;
        return obj;
    }

    static void Combine(GameObject root,Material material)
    {
        var parts=root.GetComponentsInChildren<MeshRenderer>()
            .Where(renderer=>renderer.sharedMaterial==material).ToArray();
        var instances=parts.Select(renderer=>new CombineInstance {
            mesh=renderer.GetComponent<MeshFilter>().sharedMesh,
            transform=root.transform.worldToLocalMatrix*renderer.transform.localToWorldMatrix
        }).ToArray();
        var mesh=new Mesh { name="Marco orbital - "+material.name };
        mesh.CombineMeshes(instances,true,true);
        string path=Art+"/orbital-"+material.name.Replace("orbital-","")+".asset";
        var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(existing==null) AssetDatabase.CreateAsset(mesh,path);
        else { EditorUtility.CopySerialized(mesh,existing); UnityEngine.Object.DestroyImmediate(mesh); mesh=existing; EditorUtility.SetDirty(mesh); }
        foreach(var part in parts) UnityEngine.Object.DestroyImmediate(part.gameObject);
        var combined=new GameObject(material.name,typeof(MeshFilter),typeof(MeshRenderer));
        combined.transform.SetParent(root.transform,false);
        combined.GetComponent<MeshFilter>().sharedMesh=mesh;
        combined.GetComponent<MeshRenderer>().sharedMaterial=material;
    }
}
