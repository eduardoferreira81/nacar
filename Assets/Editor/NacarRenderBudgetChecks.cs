using System;
using UnityEditor;
using UnityEngine;

public static class NacarRenderBudgetChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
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
