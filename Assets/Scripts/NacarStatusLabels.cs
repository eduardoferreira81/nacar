using System.Collections.Generic;

public static class NacarStatusLabels
{
    public static string Enemy(bool marked,int fracture,int drag)
    {
        var labels=new List<string>(3);
        if(marked) labels.Add("<color=#F4C36E>MARCA</color>");
        if(fracture>0) labels.Add("<color=#FF9276>RUP. "+fracture+"</color>");
        if(drag>0) labels.Add("<color=#80DDF2>ARR. "+drag+"</color>");
        return string.Join(" · ",labels.ToArray());
    }
}
