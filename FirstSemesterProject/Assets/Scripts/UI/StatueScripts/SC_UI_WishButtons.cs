using Unity.VisualScripting;
using UnityEngine;

public class SC_UI_WishButtons : MonoBehaviour
{
    public PlayerLife playerLife;
    public SC_Player_Stats PlayerStats;

    private void Start()
    {
        playerLife = FindAnyObjectByType<PlayerLife>();
        PlayerStats = playerLife.GetComponent<SC_Player_Stats>();
    }

    private void GoBackToGame()
    {
        Time.timeScale = 1.0f;

        foreach (StatueInteraction i in FindObjectsByType<StatueInteraction>())
        {
            i.isOpening = false;
        }
        InteractionUI.Instance.VisibleInteraction(FindAnyObjectByType<StatueInteraction>().promptText);
        GetComponentInParent<Canvas>().TryGetComponent(out eventSystemScript ui);
        ui.CloseCanva();
    }

    public void ApricotButton()
    {
        Level nextLevel = PlayerStats.HPPriceByLvlList[PlayerStats.HPLvl + 1];
        if (nextLevel.CoinsPrice <= PlayerStats.Coins && nextLevel.TalismanPrice <= PlayerStats.HPTalismans)
        {
            PlayerStats.HPTalismans -= nextLevel.TalismanPrice;
            PlayerStats.Coins -= nextLevel.CoinsPrice;
            PlayerStats.HPLvl++;

            playerLife.UpgradeMaxHP();
            GoBackToGame();
        }
        else
        {
            Debug.Log("Pas assez");
        }
    }
    public void BrancheButton()
    {
        Level nextLevel = PlayerStats.HealPriceByLvlList[PlayerStats.HealLvl + 1];
        if (nextLevel.CoinsPrice <= PlayerStats.Coins && nextLevel.TalismanPrice <= PlayerStats.HealTalismans)
        {
            PlayerStats.HealTalismans -= nextLevel.TalismanPrice;
            PlayerStats.Coins -= nextLevel.CoinsPrice;
            PlayerStats.HealLvl++;

            GoBackToGame();
        }
        else
        {
            Debug.Log("Pas assez");
        }
    }
    public void CoinButton()
    {
        Level nextLevel = PlayerStats.LuckPriceByLvlList[PlayerStats.LuckLvl + 1];
        if (nextLevel.CoinsPrice <= PlayerStats.Coins && nextLevel.TalismanPrice <= PlayerStats.LuckTalismans)
        {
            PlayerStats.LuckTalismans -= nextLevel.TalismanPrice;
            PlayerStats.Coins -= nextLevel.CoinsPrice;
            PlayerStats.LuckLvl++;
            GoBackToGame();
        }
        else
        {
            Debug.Log("Pas assez");
        }
    }
    public void BraceletButton()
    {
        Level nextLevel = PlayerStats.DamagePriceByLvlList[PlayerStats.DamageLvl + 1];
        if (nextLevel.CoinsPrice <= PlayerStats.Coins && nextLevel.TalismanPrice <= PlayerStats.DamageTalismans)
        {
            PlayerStats.DamageTalismans -= nextLevel.TalismanPrice;
            PlayerStats.Coins -= nextLevel.CoinsPrice;
            PlayerStats.DamageLvl++;
            GoBackToGame();
        }
        else
        {
            Debug.Log("Pas assez");
        }
    }

}
