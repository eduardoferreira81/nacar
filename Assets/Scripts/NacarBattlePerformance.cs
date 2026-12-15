using System;
using System.Collections.Generic;

[Serializable]
public sealed class NacarBattlePerformance
{
    [Serializable] public sealed class Score
    {
        public int id,damage,healing,protection;
    }
    [Serializable] public sealed class Ward
    {
        public int recipient,source,amount;
    }
    public List<Score> scores=new List<Score>();
    public List<Ward> wards=new List<Ward>();

    public void Reset() { scores.Clear(); wards.Clear(); }
    public Score For(int id)
    {
        var score=scores.Find(s=>s.id==id);
        if(score==null) { score=new Score {id=id}; scores.Add(score); }
        return score;
    }
    public void Damage(int id,int amount) { if(id>=0 && amount>0) For(id).damage+=amount; }
    public void Heal(int id,int amount) { if(id>=0 && amount>0) For(id).healing+=amount; }
    public void Protect(int id,int amount) { if(id>=0 && amount>0) For(id).protection+=amount; }
    public void AddWard(int recipient,int source,int amount)
    {
        if(amount>0) wards.Add(new Ward {recipient=recipient,source=source,amount=amount});
    }
    // Barriers are consumed in the order in which they were granted.
    public void Absorb(int recipient,int amount)
    {
        for(int i=0;i<wards.Count && amount>0;)
        {
            Ward ward=wards[i];
            if(ward.recipient!=recipient) { i++; continue; }
            int used=Math.Min(amount,ward.amount);
            Protect(ward.source,used); ward.amount-=used; amount-=used;
            if(ward.amount==0) wards.RemoveAt(i); else i++;
        }
    }
    public void TrimWard(int recipient,int remaining)
    {
        int total=0;
        foreach(var ward in wards) if(ward.recipient==recipient) total+=ward.amount;
        int discard=Math.Max(0,total-remaining);
        for(int i=wards.Count-1;i>=0 && discard>0;i--)
        {
            var ward=wards[i]; if(ward.recipient!=recipient) continue;
            int removed=Math.Min(discard,ward.amount); ward.amount-=removed; discard-=removed;
            if(ward.amount==0) wards.RemoveAt(i);
        }
    }
}
