using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SC_Chest : MonoBehaviour, IInteraction
{
    private enum Item
    {
        Coins,
        HealthTalisman,
        HPTalisman,
        DamageTalisman,
        LuckTalisman,
        KeyFragment
    }


    [SerializeField] Item item;
    [SerializeField] private int Quantity;
    [SerializeField] private bool EnableLuckMutiplier;
    [SerializeField] private Sprite OpenedChest;
    private bool IsOpened;

    private SC_Player_Stats inventory;
    public Canvas itemGotten;

    Image imgItem;
    TextMeshPro txtItem;

    [Header("Sounds")]
    [SerializeField] private AudioSource OpeningSound;

    private void Start()
    {
        imgItem = itemGotten.transform.GetChild(0).GetChild(0).GetComponent<Image>();
        txtItem = itemGotten.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshPro>();
    }

    void IInteraction.Interact()
    {
        if (!IsOpened)
        {
            inventory = FindAnyObjectByType<SC_Player_Stats>();
            GetComponent<SpriteRenderer>().sprite = OpenedChest;
            int luck;
            if (EnableLuckMutiplier)
            {
                luck = (int)(inventory.LuckPriceByLvlList[inventory.LuckLvl].Strengh);
            }
            else
            {
                luck = 1;
            }

            /*Array values = Enum.GetValues(typeof(Item));
            System.Random rnd = new System.Random();
            Item randomItem = (Item)values.GetValue(rnd.Next(values.Length));
            Debug.Log(randomItem.ToString());*/

            Debug.Log(item);
            switch (item)
            {
                case Item.Coins:
                    Debug.Log("coins collected " + Quantity);
                    inventory.Coins += Quantity * luck;
                    break;

                case Item.HealthTalisman:
                    Debug.Log("health collected");
                    inventory.HealTalismans += Quantity * luck;
                    break;

                case Item.DamageTalisman:
                    Debug.Log("damage collected");
                    inventory.DamageTalismans += Quantity * luck;
                    break;

                case Item.LuckTalisman:
                    Debug.Log("luck collected");
                    inventory.LuckTalismans += Quantity * luck;
                    break;

                case Item.HPTalisman:
                    Debug.Log("hp collected");
                    inventory.HPTalismans += Quantity * luck;
                    break;

                case Item.KeyFragment:
                    Debug.Log("Key fragment collected");
                    inventory.HPTalismans += 1;
                    break;
            }


            IsOpened = true;
            GetComponentInChildren<ParticleSystem>().Play();
            InteractionUI.Instance.HideInteraction();
        }




    }
    void IInteraction.EnterInteraction()
    {
        if (!IsOpened)
        {
            InteractionUI.Instance.VisibleInteraction("Open");
        }
    }

    void IInteraction.ExitInteraction()
    {
            InteractionUI.Instance.HideInteraction();

    }
}
