public static class NacarCampaignDifficulty
{
    public const int Count=3;
    public static readonly string[] Names={"Exploração","Navegação","Abismo"};
    public static int Clamp(int value) { return System.Math.Max(0,System.Math.Min(Count-1,value)); }
    public static float Health(int value) { return new[]{1f,1.55f,2.25f}[Clamp(value)]; }
    public static float Damage(int value) { return new[]{1f,1.30f,1.65f}[Clamp(value)]; }
    public static float Reward(int value) { return new[]{1f,1.45f,2f}[Clamp(value)]; }
    public static bool Unlocked(int value,bool previousCompleted)
    { return value>=0 && value<Count && (value==0 || previousCompleted); }
    public static string StarsKey(int stage,int difficulty)
    { return difficulty==0?"nacar_stage_stars_"+stage.ToString("D4"):"nacar_difficulty_"+Clamp(difficulty)+"_stars_"+stage.ToString("D4"); }
}
