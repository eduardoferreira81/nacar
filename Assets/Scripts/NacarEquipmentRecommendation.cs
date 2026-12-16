using System;

public static class NacarEquipmentRecommendation
{
    public enum Priority { Balanced, Damage, Defense, Support }

    // Compare changes as fractions of the current stats, including resonance.
    public static double Score(int attackDelta,int healthDelta,int speedDelta,int attack,int health,int speed)
    {
        return .45*attackDelta/Math.Max(1,attack)+.35*healthDelta/Math.Max(1,health)+
               .20*speedDelta/Math.Max(1,speed);
    }

    public static double Score(int attackDelta,int healthDelta,int speedDelta,int attack,int health,int speed,Priority priority)
    {
        double a=.45,h=.35,s=.20;
        switch(priority)
        {
            case Priority.Damage: a=.60; h=.25; s=.15; break;
            case Priority.Defense: a=.20; h=.60; s=.20; break;
            case Priority.Support: a=.20; h=.35; s=.45; break;
        }
        return a*attackDelta/Math.Max(1,attack)+h*healthDelta/Math.Max(1,health)+s*speedDelta/Math.Max(1,speed);
    }

    public static bool Better(double score,double best)
    {
        return score>best+0.000001;
    }
}
