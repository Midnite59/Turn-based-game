using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BattleLogic;
using System.Linq;

//[CreateAssetMenu(menuName = "Battle Logic/Skill")]
public class UseItem : CharSkill
{
    public int slot;
    public override bool HasEnoughResources(GameState state, Actor user)
    {
        return false;
    }
    public override Stance GetArt(GameState state, Actor user) 
    {
        return Stance.None;
    }
    public override void Animate(GameState gsIN, GameState gsOUT, int userid, List<int> targetids)
    {
        BattleManager.batman.QueueEvent(GetEvent(gsOUT));
        // I dont have to return anything! >:)
    }
    public override GameState Execute(GameState state, Actor user, List<Actor> targets, out BattleFlags flags)
    {
        flags = BattleFlags.None;
        return state.UseItem(slot, user);
    }
}