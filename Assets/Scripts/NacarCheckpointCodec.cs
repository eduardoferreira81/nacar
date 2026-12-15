// Checks accidental corruption before Unity deserializes a battle checkpoint.
public static class NacarCheckpointCodec
{
    public static string Encode(string json)
    {
        return NacarProgressStore.Checksum(json)+":"+json;
    }

    public static bool TryDecode(string stored,out string json)
    {
        json=null;
        if(string.IsNullOrWhiteSpace(stored)) return false;
        // Older checkpoints were stored as plain JSON.
        if(stored.TrimStart().StartsWith("{")) { json=stored; return true; }
        if(stored.Length<10 || stored[8]!=':') return false;
        string payload=stored.Substring(9);
        if(stored.Substring(0,8)!=NacarProgressStore.Checksum(payload)) return false;
        json=payload;
        return true;
    }
}
