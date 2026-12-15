using System.Collections.Generic;

public static class NacarStatusLabels
{
    public static string EnemyDetails(bool marked,int fracture,int drag)
    {
        var lines=new List<string>(3);
        if(marked) lines.Add("Marca · próximo golpe recebe +40% de dano.");
        if(fracture>0) lines.Add("Casco rompido · +25% de dano · "+fracture+" ação(ões).");
        if(drag>0) lines.Add("Arrasto · velocidade −32% · "+drag+" ação(ões).");
        return lines.Count==0?"Sem efeitos ativos.":string.Join("\n",lines.ToArray());
    }

    public static string Enemy(bool marked,int fracture,int drag)
    {
        var labels=new List<string>(3);
        if(marked) labels.Add("<color=#F4C36E>MARCA</color>");
        if(fracture>0) labels.Add("<color=#FF9276>RUP. "+fracture+"</color>");
        if(drag>0) labels.Add("<color=#80DDF2>ARR. "+drag+"</color>");
        return string.Join(" · ",labels.ToArray());
    }
}
