using System;

public static class NacarEquipmentRecommendation
{
    // Compare changes as fractions of the current stats, including resonance.
    public static double Score(int attackDelta,int healthDelta,int speedDelta,int attack,int health,int speed)
    {
        return .45*attackDelta/Math.Max(1,attack)+.35*healthDelta/Math.Max(1,health)+
               .20*speedDelta/Math.Max(1,speed);
    }

    public static bool Better(double score,double best)
    {
        return score>best+0.000001;
    }
}
