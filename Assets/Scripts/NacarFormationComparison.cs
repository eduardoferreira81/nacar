using System.Collections.Generic;
using System.Linq;

public static class NacarFormationComparison
{
    public const int Capacity=3;

    public static List<int> Replace(IList<int> current,int candidate,int slot,ICollection<int> owned)
    {
        if(current==null || owned==null || !owned.Contains(candidate) || current.Contains(candidate) ||
           current.Count>Capacity || slot<0 || slot>current.Count || slot>=Capacity) return null;
        var result=new List<int>(current);
        if(slot==result.Count) result.Add(candidate); else result[slot]=candidate;
        return result;
    }

    public static int FactionBonus(int hero,ICollection<int> formation,System.Func<int,string> faction)
    {
        if(formation==null || !formation.Contains(hero)) return 0;
        int allies=formation.Count(id=>faction(id)==faction(hero));
        return System.Math.Min(8,System.Math.Max(0,allies-1)*4);
    }
}
