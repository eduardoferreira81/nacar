public static class NacarBattleSpeed
{
    public const int Levels=3;
    public static int Normalize(int value) { return value>=1 && value<=Levels?value:1; }
    public static int Next(int value) { return Normalize(value)%Levels+1; }

    // Pause takes precedence over the saved combat speed.
    public static float TimeScale(bool paused,bool inBattle,int speed)
    {
        return paused?0f:inBattle?Normalize(speed):1f;
    }
}
