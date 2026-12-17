using System;
using System.Collections.Generic;
using UnityEngine;
using BattleLogic;

[CreateAssetMenu(fileName = "BattleItems", menuName = "Battle Logic/BattleItems")]
public class BattleItems : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public string id;
        public BattleItem item;
    }

    void SetupDictionary() 
    {
        _items = new Dictionary<string, BattleItem> ();
        foreach (var item in setupitems) 
        {
            if (_items.ContainsKey(item.id)) 
            {
                Debug.LogError("bro mapped two items to one id :cry:");
            }
            _items[item.id] = item.item;
        }
    }

    private Dictionary<string, BattleItem> _items;
    public Dictionary<string, BattleItem> items 
    { get 
        {
            if (_items == null)
            {
                SetupDictionary();
            }
            return _items;
        } 
    }
    [SerializeField]
    private List<Entry> setupitems;
    /*
    public void SelfBuff(Buff buff)
    {
        GameState gs = GameLoop.instance.gs;
        gs = gs.WithActor(gs.GetActor(GameLoop.instance.itemResolverID).WithBuff(new Buff(buff.duration, buff.effect, buff.uid)));
        GameLoop.instance.gs = gs;
        //notify change?
    }
    */
    public void ApplyActorStatus(int flags) 
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        //CharStats s = actor.stats;
        actor = actor.WithStatus(actor.status.AddStatus((ActorStatus.Flags)flags));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
        //notify change?
    }
    public void RemoveActorStatus(int flags)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        //CharStats s = actor.stats;
        actor = actor.WithStatus(actor.status.RemoveStatus((ActorStatus.Flags)flags));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
        //notify change?
    }
    public void ApplyTrueAtk(float mod) 
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.tMaxhp, s.tatk + mod, s.tdef, s.teff, s.tspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyFalseAtk(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.fMaxhp, s.fatk + mod, s.fdef, s.feff, s.fspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyTrueDef(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.tMaxhp, s.tatk, s.tdef + mod, s.teff, s.tspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyFalseDef(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.fMaxhp, s.fatk, s.fdef + mod, s.feff, s.fspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyTrueEff(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.tMaxhp, s.tatk, s.tdef, s.teff + mod, s.tspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyFalseEff(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.fMaxhp, s.fatk, s.fdef, s.feff + mod, s.fspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyTrueSpd(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.tMaxhp, s.tatk, s.tdef, s.teff, s.tspd + mod));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyFalseSpd(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.fMaxhp, s.fatk, s.fdef, s.feff, s.fspd + mod));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyTrueMaxHP(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.tMaxhp + mod, s.tatk, s.tdef, s.teff, s.tspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
    public void ApplyFalseMaxHP(float mod)
    {
        GameState gs = GameLoop.instance.gs;
        Actor actor = gs.GetActor(GameLoop.instance.itemResolverID);
        CharStats s = actor.stats;
        actor = actor.WithStats(s.WithTrues(s.fMaxhp + mod, s.fatk, s.fdef, s.feff, s.fspd));
        gs = gs.WithActor(actor);
        GameLoop.instance.gs = gs;
    }
}
