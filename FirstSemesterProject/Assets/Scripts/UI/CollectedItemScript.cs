using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class CollectedItemScript : MonoBehaviour
{
    // faire deux switch : un qui regarde ce qu'est l'objet qui est cassé ou qui a été interagit avec.
    // le deuxieme est dans un des cases -> si et seulement si l'objet interagit est un coffres car plusieurs possibilités de récompenses 

    // possibilités de mettre des publics sprites pour pouvoir changer la source image? -> sinon autre possibilité d'ernestin mais je l'ai déjà oubliée... Yes...

    [SerializeField] private Sprite coin;
    [SerializeField] private Sprite branch;
    [SerializeField] private Sprite bracelet;
    [SerializeField] private Sprite coinLuck;
    [SerializeField] private Sprite apricot;


    public SC_Player_Stats stats;

    public Canvas colllectedItemInterface;
    private Image ImageItemCollected;
    private TextMeshPro textOfItem;
    public GameObject itemCollected;

    public GameObject destroyable; 

    void Start()
    {
        destroyable = gameObject;
        ImageItemCollected = colllectedItemInterface.transform.GetChild(0).GetComponent<Image>();
        textOfItem = colllectedItemInterface.transform.GetChild(1).GetComponent<TextMeshPro>();
    }

    public void ShowItemGotten()
    {
        switch (gameObject.name)
        {
            case "Crate":
                ImageItemCollected.sprite = coin;
                textOfItem.text = stats.HPTalismans;
                break;

            case "Chest":
                switch (itemCollected.name)
                {
                    case "Coins":
                        ImageItemCollected.sprite = coin;

                        break;

                    case "HealthTalisman":
                        ImageItemCollected.sprite = branch;
                        break;

                    case "DamageTalisman":
                        ImageItemCollected.sprite = bracelet;
                        break;

                    case "LuckTalisman":
                        ImageItemCollected.sprite = coinLuck;
                        break;

                    case "HPTalisman":
                        ImageItemCollected.sprite = apricot;
                        break;
                }
                break;

        }
    }

}


apricot.text = stats.HPTalismans + "/1";
branch.text = stats.HealTalismans + "/1";
bracelet.text = stats.DamageTalismans + "/1";
coin.text = stats.LuckTalismans + "/1";