using UnityEngine;
using TMPro;

public class GetPlayerInventoryScript : MonoBehaviour
{
    private SC_Player_Stats stats;

    public TextMeshProUGUI apricot;
    public TextMeshProUGUI branch;
    public TextMeshProUGUI bracelet;
    public TextMeshProUGUI coin;


    private void Start()
    {
        stats = FindAnyObjectByType<SC_Player_Stats>();
    }
    private void Update()
    {
        apricot.text = stats.HPTalismans + "/1";
        branch.text = stats.HealTalismans + "/1";
        bracelet.text = stats.DamageTalismans + "/1";
        coin.text = stats.LuckTalismans + "/1";
    }
}
