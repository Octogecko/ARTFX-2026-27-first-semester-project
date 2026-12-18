
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Level
{
    public int Strength;
    public int TalismanPrice;
    public int CoinsPrice;
}

public class SC_Player_Stats : MonoBehaviour
{
    [Header("Struct of Stenght / Price")]
    public static List<Level> HealPriceByLvlList;
    public static List<Level> DamagePriceByLvlList;
    public static List<Level> LuckPriceByLvlList;
    public static List<Level> HPPriceByLvlList;

    [Header("Stats Levels")]
    public static int HealLvl;
    public static int DamageLvl;
    public static int LuckLvl;
    public static int HPLvl;
    public static float LuckStrengh;

    [Header("Player Inventory")]
    public static int HealTalismans;
    public static int DamageTalismans;
    public static int LuckTalismans;
    public static int HPTalismans;
    public static int Coins;
    public static int keyParts;
}
