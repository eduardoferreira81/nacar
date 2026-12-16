using UnityEngine;

public static class NacarBattleLayout
{
    public static bool Compact(float width,float height)
    {
        return width>0f && height>0f && width/height<1.6f;
    }

    public static Rect Actions(bool compact)
    {
        return compact?Rect.MinMaxRect(.04f,.13f,.96f,.35f):Rect.MinMaxRect(.50f,.13f,.96f,.45f);
    }

    public static Rect Roster(bool compact)
    {
        return compact?Rect.MinMaxRect(.04f,.36f,.96f,.49f):Rect.MinMaxRect(.04f,.14f,.48f,.36f);
    }
}
