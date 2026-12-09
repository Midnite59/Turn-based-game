using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BattleLogic; // B)
using static TeamSetup;

public class EncountersOhNo : DungeonBlockAnchorObject
{
    public List<CharAttr> enemies;
    public List<Inventory> eqItems;
    // Start is called before the first frame update
    public void Init(EncounterTable.Entry entry)
    {
        enemies = entry.enemies;
        eqItems = entry.eqItems;
    }
}
