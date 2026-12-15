using System;
using UnityEditor;
using UnityEngine;

public static class NacarBattleGradeChecks
{
    public static void RunFromCommandLine()
    {
        GameObject cameraObject=null;
        RenderTexture source=null,destination=null;
        Texture2D sample=null,readback=null;
        var previous=RenderTexture.active;
        try
        {
            var shader=Resources.Load<Shader>("NacarBattleGrade");
            if(shader==null || !shader.isSupported) throw new Exception("Shader de cor indisponível.");
            cameraObject=new GameObject("Grade check",typeof(Camera),typeof(NacarBattleGrade));
            var grade=cameraObject.GetComponent<NacarBattleGrade>();
            source=new RenderTexture(32,32,0);
            destination=new RenderTexture(32,32,0);
            sample=new Texture2D(32,32,TextureFormat.RGB24,false);
            var colors=new Color[32*32];
            for(int i=0;i<colors.Length;i++) colors[i]=new Color(.32f,.46f,.55f);
            sample.SetPixels(colors); sample.Apply();
            Graphics.Blit(sample,source);
            readback=new Texture2D(32,32,TextureFormat.RGB24,false);
            Color Read()
            {
                RenderTexture.active=destination;
                readback.ReadPixels(new Rect(0,0,32,32),0,0); readback.Apply();
                return readback.GetPixel(16,16);
            }
            grade.Configure(false,"vigilia"); grade.Apply(source,destination);
            Color off=Read();
            grade.Configure(true,"vigilia"); grade.Apply(source,destination);
            Color warm=Read();
            grade.SetFocus(12f,2f);
            var focusFlags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            if((float)typeof(NacarBattleGrade).GetField("focusDistance",focusFlags).GetValue(grade)!=12f ||
               (float)typeof(NacarBattleGrade).GetField("focusStrength",focusFlags).GetValue(grade)!=1f ||
               (cameraObject.GetComponent<Camera>().depthTextureMode & DepthTextureMode.Depth)==0)
                throw new Exception("Foco de combate inválido.");
            grade.SetFocus(12f,0f);
            grade.Configure(true,"tormentas"); grade.Apply(source,destination);
            Color cool=Read();
            if(!grade.enabled || Mathf.Abs(warm.r-off.r)<.002f || Mathf.Abs(warm.r-cool.r)<.002f)
                throw new Exception("A correção de cor regional não alterou a imagem.");
            grade.Configure(false,"vigilia");
            if(grade.enabled) throw new Exception("A correção de cor permaneceu ativa.");
            Debug.Log("NACAR_BATTLE_GRADE_CHECKS_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(source!=null) { source.Release(); UnityEngine.Object.DestroyImmediate(source); }
            if(destination!=null) { destination.Release(); UnityEngine.Object.DestroyImmediate(destination); }
            if(sample!=null) UnityEngine.Object.DestroyImmediate(sample);
            if(readback!=null) UnityEngine.Object.DestroyImmediate(readback);
        }
        EditorApplication.Exit(0);
    }
}
