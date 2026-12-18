
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Level
{
    public int Strengh;
    public int TalismanPrice;
    public int CoinsPrice;
}

public class SC_Player_Stats : MonoBehaviour
{
    [Header("Struct of Stenght / Price")]
    public List<Level> HealPriceByLvlList;
    public List<Level> DamagePriceByLvlList;
    public List<Level> LuckPriceByLvlList;
    public List<Level> HPPriceByLvlList;

    [Header("Stats Levels")]
    public int HealLvl;
    public int DamageLvl;
    public int LuckLvl;
    public int HPLvl;
    public float LuckStrengh;

    [Header("Player Inventory")]
    public int HealTalismans;
    public int DamageTalismans;
    public int LuckTalismans;
    public int HPTalismans;
    public int Coins;
    public int keyParts;
}
