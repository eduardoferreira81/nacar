using System;
using UnityEditor;
using UnityEngine;

public static class NacarSceneryPlacementChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var origin=new Vector3(2,0,3);
            var forward=new[]{0f,7.2f,14.4f};
            var lateral=new[]{0f,1.2f,0f};
            if(NacarSceneryPlacement.EncounterOffset(false,2,forward,lateral,4)!=Vector3.zero ||
               NacarSceneryPlacement.EncounterOffset(true,2,forward,lateral,4)!=new Vector3(1.2f,0,7.2f) ||
               NacarSceneryPlacement.EncounterOffset(true,3,null,null,4)!=new Vector3(0,0,8) ||
               NacarSceneryPlacement.EncounterOffset(true,4,forward,lateral,4)!=Vector3.zero)
                throw new Exception("Deslocamento de percurso inválido.");
            if(NacarSceneryPlacement.EncounterOrigin(origin,0,forward,lateral)!=origin ||
               NacarSceneryPlacement.EncounterOrigin(origin,2,forward,lateral)!=new Vector3(3.2f,0,10.2f) ||
               NacarSceneryPlacement.EncounterOrigin(origin,3,forward,lateral)!=new Vector3(2,0,17.4f) ||
               NacarSceneryPlacement.EncounterOrigin(origin,2,null,null)!=origin)
                throw new Exception("Posição de módulo por encontro inválida.");
            var parent=new GameObject("Scenic motion test");
            try
            {
                NacarScenicMotion.Build("unknown",parent.transform);
                if(parent.transform.childCount!=0) throw new Exception("Região desconhecida aceita.");
                foreach(string region in new[]{"vigilia","agulhas","tormentas","espiral"})
                    NacarScenicMotion.Build(region,parent.transform);
                if(parent.transform.childCount!=4) throw new Exception("Movimento regional ausente.");
                foreach(var motion in parent.GetComponentsInChildren<NacarScenicMotion>())
                    if(motion.GetComponentsInChildren<MeshRenderer>().Length<8)
                        throw new Exception("Detalhes animados ausentes.");
            }
            finally { UnityEngine.Object.DestroyImmediate(parent); }
            Debug.Log("NACAR_SCENERY_PLACEMENT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
