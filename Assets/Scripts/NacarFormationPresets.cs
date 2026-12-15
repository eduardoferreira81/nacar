using System.Collections.Generic;
using System.Linq;

public static class NacarFormationPresets
{
    public const int Count=3;

    public static List<int> Validate(IEnumerable<int> ids,ICollection<int> owned)
    {
        return (ids??Enumerable.Empty<int>()).Where(owned.Contains).Distinct().Take(3).ToList();
    }

    public static string Encode(IEnumerable<int> ids)
    {
        return string.Join(",",ids.Select(id=>id.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray());
    }

    public static List<int> Decode(string value,ICollection<int> owned)
    {
        var ids=new List<int>();
        foreach(string part in (value??"").Split(','))
            if(int.TryParse(part,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int id)) ids.Add(id);
        return Validate(ids,owned);
    }
}
