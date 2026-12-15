using System;
using UnityEditor;
using UnityEngine;

// Reusable roadside landmarks. All geometry is authored here and saved as prefabs.
public static class NacarRouteLandmarkSetup
{
    const string Art="Assets/Art/Environments/Scenery";
    const string Prefabs="Assets/Resources/Campaign/Scenery";

    public static void BuildFromCommandLine()
    {
        try
        {
            var stone=MaterialAt("PedraMarinha",new Color(.53f,.59f,.56f),.12f,false);
            var brass=MaterialAt("LatãoDeRota",new Color(.70f,.49f,.25f),.75f,false);
            var glass=MaterialAt("VidroDeMaré",new Color(.25f,.83f,.74f),.38f,true);
            var storm=MaterialAt("VidroDeÍon",new Color(.35f,.61f,.97f),.38f,true);
            Mesh ring=RingMesh();
            var root=new GameObject("Baliza da Vigília");
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.12f,0),new Vector3(.72f,.12f,.72f),stone);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.28f,0),new Vector3(.57f,.055f,.57f),brass);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.79f,0),new Vector3(.24f,.48f,.24f),stone);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,1.26f,0),new Vector3(.39f,.08f,.39f),brass);
            var halo=Ring(root,ring,new Vector3(0,1.83f,0),.48f,brass);
            halo.transform.localRotation=Quaternion.Euler(0,0,14);
            Part(root,PrimitiveType.Sphere,new Vector3(0,1.83f,0),new Vector3(.39f,.68f,.39f),glass);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,2.34f,0),new Vector3(.22f,.05f,.22f),brass);
            Save(root,"BalizaVigilia");

            root=new GameObject("Condutor da Coroa");
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.13f,0),new Vector3(.65f,.13f,.65f),stone);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,.31f,0),new Vector3(.49f,.055f,.49f),brass);
            Part(root,PrimitiveType.Cylinder,new Vector3(0,1.10f,0),new Vector3(.19f,.76f,.19f),stone);
            for(int i=0;i<3;i++)
            {
                var coil=Ring(root,ring,new Vector3(0,.89f+i*.38f,0),.40f-i*.035f,brass);
                coil.transform.localRotation=Quaternion.Euler(i*12f,0,0);
            }
            Part(root,PrimitiveType.Sphere,new Vector3(0,1.98f,0),new Vector3(.40f,.62f,.40f),storm);
            Ring(root,ring,new Vector3(0,2.02f,0),.48f,brass).transform.localRotation=Quaternion.Euler(70,0,20);
            Save(root,"CondutorTormentas");
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_ROUTE_LANDMARKS_READY");
            if(Application.isBatchMode) EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); if(Application.isBatchMode) EditorApplication.Exit(1); else throw; }
    }

    static Material MaterialAt(string name,Color color,float metal,bool glow)
    {
        string path=Art+"/"+name+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(mat==null) { mat=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat,path); }
        mat.color=color; mat.SetFloat("_Metallic",metal); mat.SetFloat("_Glossiness",.55f);
        if(glow) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor",color*.35f); }
        EditorUtility.SetDirty(mat); return mat;
    }
    static GameObject Part(GameObject root,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
    {
        var obj=GameObject.CreatePrimitive(type); obj.transform.SetParent(root.transform,false);
        obj.transform.localPosition=pos; obj.transform.localScale=scale;
        UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial=mat; return obj;
    }
    static GameObject Ring(GameObject root,Mesh mesh,Vector3 pos,float radius,Material mat)
    {
        var obj=new GameObject("Anel",typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(root.transform,false); obj.transform.localPosition=pos;
        obj.transform.localScale=Vector3.one*radius;
        obj.GetComponent<MeshFilter>().sharedMesh=mesh; obj.GetComponent<MeshRenderer>().sharedMaterial=mat; return obj;
    }
    static Mesh RingMesh()
    {
        string path=Art+"/AnelDeBaliza.asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(mesh!=null) return mesh;
        const int n=48,m=8; var vertices=new Vector3[n*m]; var triangles=new int[n*m*6];
        for(int i=0;i<n;i++) for(int j=0;j<m;j++)
        {
            float a=2*Mathf.PI*i/n,b=2*Mathf.PI*j/m,r=1f+.085f*Mathf.Cos(b);
            vertices[i*m+j]=new Vector3(r*Mathf.Cos(a),.085f*Mathf.Sin(b),r*Mathf.Sin(a));
            int k=(i*m+j)*6,x=i*m+j,y=((i+1)%n)*m+j,z=i*m+(j+1)%m,w=((i+1)%n)*m+(j+1)%m;
            triangles[k]=x; triangles[k+1]=z; triangles[k+2]=y;
            triangles[k+3]=z; triangles[k+4]=w; triangles[k+5]=y;
        }
        mesh=new Mesh{name="Anel de baliza",vertices=vertices,triangles=triangles};
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh,path); return mesh;
    }
    static void Save(GameObject root,string name)
    {
        PrefabUtility.SaveAsPrefabAsset(root,Prefabs+"/"+name+".prefab"); UnityEngine.Object.DestroyImmediate(root);
    }
}
