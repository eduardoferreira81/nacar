using System;
using UnityEditor;
using UnityEngine;

public static class NacarRenderBudgetChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var shadows=ShadowQuality.All;
            int resolution=(int)ShadowResolution.High, cascades=4;
            bool active=false;
            var saved=ShadowQuality.Disable;
            int savedResolution=0,savedCascades=0;
            void Apply(bool economy)=>NacarRenderBudget.ApplyShadows(economy,ref shadows,ref resolution,ref cascades,
                ref active,ref saved,ref savedResolution,ref savedCascades);
            Apply(true); Apply(true);
            if(!active || shadows!=ShadowQuality.HardOnly || resolution!=(int)ShadowResolution.Low || cascades!=0)
                throw new Exception("Sombras de economia inválidas.");
            Apply(false);
            if(active || shadows!=ShadowQuality.All || resolution!=(int)ShadowResolution.High || cascades!=4)
                throw new Exception("Qualidade original não restaurada.");
            shadows=ShadowQuality.Disable; Apply(true); Apply(false);
            if(shadows!=ShadowQuality.Disable) throw new Exception("Sombras desativadas foram reativadas.");
            foreach(bool mobile in new[]{false,true})
                foreach(bool battery in new[]{false,true})
                {
                    if(NacarRenderBudget.FrameRate(mobile,battery)!=(mobile && battery?30:60))
                        throw new Exception("Limite de quadros inválido.");
                    for(int count=0;count<=64;count++)
                    {
                        int actual=NacarRenderBudget.BurstCount(count,mobile,battery);
                        int expected=mobile && battery?Mathf.CeilToInt(count*.5f):count;
                        if(actual!=expected) throw new Exception("Orçamento de partículas inválido.");
                    }
                }
            Debug.Log("NACAR_RENDER_BUDGET_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
