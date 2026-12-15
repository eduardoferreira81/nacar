using System;
using UnityEditor;
using UnityEngine;

public static class NacarPortraitChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            foreach(float image in new[]{.667f,1f,1.6f})
                foreach(float frame in new[]{.7f,1f,1.8f})
                {
                    Rect crop=NacarPortraitImage.Crop(image,frame);
                    if(crop.xMin<-.001f || crop.yMin<-.001f || crop.xMax>1.001f || crop.yMax>1.001f ||
                       Mathf.Abs(image*crop.width/crop.height-frame)>.001f)
                        throw new Exception("Recorte distorcido.");
                }
            if(NacarPortraitImage.Crop(0,1)!=new Rect(0,0,1,1)) throw new Exception("Recorte inválido.");
            Debug.Log("NACAR_PORTRAIT_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
