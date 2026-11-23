using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Item", menuName = "Battle Logic/Battle Item")]
public class BattleItem : ScriptableObject
{
    public UnityEvent activeAbility;
    public UnityEvent constantPassive;
    public UnityEvent constantPassiveExit;
    public UnityEvent turnstartPassive;
}