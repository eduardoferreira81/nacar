using UnityEngine;

public static class NacarBattleLayout
{
    public static bool Compact(float width,float height)
    {
        return width>0f && height>0f && width/height<1.6f;
    }

    public static Rect Actions(bool compact)
    {
        return compact?Rect.MinMaxRect(.04f,.13f,.96f,.35f):Rect.MinMaxRect(.50f,.13f,.96f,.40f);
    }

    public static Rect Roster(bool compact)
    {
        return compact?Rect.MinMaxRect(.04f,.36f,.96f,.49f):Rect.MinMaxRect(.04f,.14f,.48f,.36f);
    }

    // The utility controls share one grid in the safe area on every aspect ratio.
    public static Rect Utility(bool compact,int index)
    {
        if(compact)
        {
            int column=index%3, row=index/3;
            float x=.04f+column*.31f, y=.50f+row*.065f;
            return Rect.MinMaxRect(x,y,x+.29f,y+.055f);
        }
        int col=index%2, line=index/2;
        float left=.55f+col*.205f, bottom=.47f+line*.065f;
        return Rect.MinMaxRect(left,bottom,left+.19f,bottom+.055f);
    }

    // Wide screens keep the common controls in a single row above actions.
    public static Rect WideQuickControl(int index)
    {
        float left=.50f+index*.116f;
        return Rect.MinMaxRect(left,.415f,left+.112f,.48f);
    }

    // On touch devices reserve a minimum canvas-space target height. The
    // normalized desktop utility grid can be shorter than a finger on wide phones.
    public static Rect TouchUtility(bool compact,int index,float canvasHeight)
    {
        float height=Mathf.Min(.10f,Mathf.Max(.07f,48f/Mathf.Max(1f,canvasHeight)));
        float gap=.012f;
        int columns=compact?3:2;
        int col=index%columns,row=index/columns;
        float x=compact?.04f+col*.31f:.55f+col*.205f;
        float y=(compact?.50f:.47f)+row*(height+gap);
        return Rect.MinMaxRect(x,y,x+(compact?.29f:.19f),y+height);
    }
}
