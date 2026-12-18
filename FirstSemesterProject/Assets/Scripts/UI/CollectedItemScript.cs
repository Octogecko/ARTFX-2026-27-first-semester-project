using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectedItemScript : MonoBehaviour
{
    // faire deux switch : un qui regarde ce qu'est l'objet qui est cassé ou qui a été interagit avec.
    // le deuxieme est dans un des cases -> si et seulement si l'objet interagit est un coffres car plusieurs possibilités de récompenses 

    [SerializeField] private Sprite coin;
    [SerializeField] private Sprite branch;
    [SerializeField] private Sprite bracelet;
    [SerializeField] private Sprite coinLuck;
    [SerializeField] private Sprite apricot;
    [SerializeField] private Sprite keyfragment;


    public SC_Player_Stats stats;
    public SC_Chest itemGotten;

    public Canvas colllectedItemInterface;
    public Image ImageItemCollected;
    public TextMeshProUGUI textOfItem;

    public SC_Chest.Item itemCollected;

    private GameObject destroyable; 

    void Start()
    {
        destroyable = gameObject;

    }

    IEnumerator StopShowing()
    {
        Debug.Log("Hiding Interaction");
        yield return new WaitForSeconds(2);
        ImageItemCollected.gameObject.SetActive(false);
        textOfItem.gameObject.SetActive(false);
    }

    public void ShowItemGotten(SC_Chest.Item item)
    {
                Debug.Log("You opened a desert chest"); //Need to get the item of the other script. Else it won't pick the right item to show (picks the first one of Item).
                string itemReceived = item.ToString();
                Debug.Log(item);
                Debug.Log(itemCollected);
                switch (itemReceived)
                {
                    case "HPTalisman":
                        Debug.Log("APRICOTGOT ");
                        ImageItemCollected.sprite = apricot;
                        ImageItemCollected.gameObject.SetActive(true);
                        textOfItem.text = "+" + itemGotten.Quantity + " || total : " + stats.HPTalismans;
                        textOfItem.gameObject.SetActive(true);
                        StartCoroutine(StopShowing());
                        break;

                    case "HealthTalisman":
                        Debug.Log("BRANCHGOT");
                        ImageItemCollected.sprite = branch;
                        ImageItemCollected.gameObject.SetActive(true);
                        textOfItem.text = "+" + itemGotten.Quantity + " || total : " + stats.HealTalismans;
                        textOfItem.gameObject.SetActive(true);
                        StartCoroutine(StopShowing());
                        break;

                    case "Coins":
                        Debug.Log("COINSGOT");
                        ImageItemCollected.sprite = coin;
                        ImageItemCollected.gameObject.SetActive(true);
                        textOfItem.text = "total : " + stats.Coins;
                        textOfItem.gameObject.SetActive(true);
                        StartCoroutine(StopShowing());
                        break;


                    case "DamageTalisman":
                        Debug.Log("BRACELETGOT");
                        ImageItemCollected.sprite = bracelet;
                        ImageItemCollected.gameObject.SetActive(true);
                        textOfItem.text = "+" + itemGotten.Quantity + " || total : " + stats.DamageTalismans;
                        textOfItem.gameObject.SetActive(true);
                        StartCoroutine(StopShowing());
                        break;


                    case "LuckTalisman":
                        Debug.Log("LUCKYCOINGOT");
                        ImageItemCollected.sprite = coinLuck;
                        ImageItemCollected.gameObject.SetActive(true);
                        textOfItem.text = "+" + itemGotten.Quantity + " || total : " + stats.LuckTalismans;
                        textOfItem.gameObject.SetActive(true);
                        StartCoroutine(StopShowing());
                        break;

                    case "KeyFragment":
                        Debug.Log("KEEEEYYYY ");
                        ImageItemCollected.sprite = keyfragment;
                        ImageItemCollected.gameObject.SetActive(true);
                        textOfItem.text = "+" + itemGotten.Quantity + " || total : " + stats.keyParts;
                        textOfItem.gameObject.SetActive(true);
                        StartCoroutine(StopShowing());
                        break;
                }
        
    }

    public void ShowCrateItem (int Quantity)
    {
        Debug.Log("Crate Open ");
        ImageItemCollected.sprite = coin;
        ImageItemCollected.gameObject.SetActive(true);
        textOfItem.text = "+" + Quantity + " || total : " + stats.Coins;
        textOfItem.gameObject.SetActive(true);
        StartCoroutine(StopShowing());
    }
}