using System;
using System.Globalization;
using System.Text;
using System.Collections.Generic;
using System.Linq;

public static class NacarCollectionRules
{
    public static bool ToggleFavorite(IList<int> favorites,int id)
    {
        if(favorites.Remove(id)) return false;
        favorites.Add(id);
        return true;
    }

    public static string Normalize(string text)
    {
        if(string.IsNullOrWhiteSpace(text)) return "";
        var builder=new StringBuilder();
        foreach(char c in text.Trim().Normalize(NormalizationForm.FormD))
            if(CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark)
                builder.Append(char.ToLowerInvariant(c));
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    public static bool Matches(string query,params string[] fields)
    {
        string term=Normalize(query);
        if(term.Length==0) return true;
        foreach(string field in fields)
            if(Normalize(field).IndexOf(term,StringComparison.Ordinal)>=0) return true;
        return false;
    }

    public static int RarityOrder(string rarity)
    {
        switch(Normalize(rarity))
        {
            case "vela": return 0;
            case "cardume": return 1;
            case "mare": return 2;
            case "aurora": return 3;
            default: return -1;
        }
    }

    public static IEnumerable<T> Sort<T>(IEnumerable<T> items,int order,
        Func<T,string> name,Func<T,string> rarity,Func<T,int> level)
    {
        if(order==1) return items.OrderByDescending(x=>RarityOrder(rarity(x))).ThenBy(x=>Normalize(name(x)),StringComparer.Ordinal);
        if(order==2) return items.OrderByDescending(level).ThenBy(x=>Normalize(name(x)),StringComparer.Ordinal);
        return items.OrderBy(x=>Normalize(name(x)),StringComparer.Ordinal);
    }
}
