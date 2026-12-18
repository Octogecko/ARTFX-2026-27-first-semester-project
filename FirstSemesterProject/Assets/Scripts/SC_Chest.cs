using System;
using UnityEngine;

public class SC_Chest : MonoBehaviour, IInteraction
{
    public enum Item
    {
        HealthTalisman,
        HPTalisman,
        DamageTalisman,
        //Coins,
        LuckTalisman,
        KeyFragment
    }


    public Item item;
    [SerializeField] private bool EnableLuckMutiplier;
    [SerializeField] private Sprite OpenedChest;
    private bool IsOpened;

    private SC_Player_Stats inventory;
    [SerializeField] CollectedItemScript collection;
    int multiplier;
    private static System.Random rnd = new System.Random();
    public int Quantity;
    public Item itemGotten;
    public bool endChest = false;
    public Item randomItem;


    [Header("Sounds")]
    [SerializeField] private AudioSource OpeningSound;
    
    private void Start()
    {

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
                if ( luck >= rnd.Next(0, 10))
                {
                    multiplier = 2;
                }
                else
                {
                    multiplier = 1;
                }
            }

            if (endChest)
            {
                randomItem = GetKey<Item>();
                Console.WriteLine(randomItem);
            }
            else
            {
                randomItem = GetRandomEnumValue<Item>();
                Console.WriteLine(randomItem);
            }
            

            


            /*Array values = Enum.GetValues(typeof(Item));
            System.Random rnd = new System.Random();
            Item randomItem = (Item)values.GetValue(rnd.Next(values.Length));
            Debug.Log(randomItem.ToString());*/

            Debug.Log(randomItem);
            Debug.Log(multiplier);
            switch (randomItem)
            {
                /*case Item.Coins:
                    int coinsGotten = rnd.Next(5, 15);
                    Quantity = coinsGotten * multiplier;
                    inventory.Coins += Quantity;
                    Debug.Log("coins collected " + coinsGotten*multiplier);
                    collection.ShowItemGotten(randomItem);
                    break;*/

                case Item.HealthTalisman:
                    Debug.Log("health collected");
                    Quantity = 1 * multiplier;
                    inventory.HealTalismans += 1 * multiplier;
                    collection.ShowItemGotten(randomItem);
                    break;

                case Item.DamageTalisman:
                    Debug.Log("damage collected");
                    Quantity = 1 * multiplier;
                    inventory.DamageTalismans += 1 * multiplier;
                    collection.ShowItemGotten(randomItem);
                    break;

                case Item.LuckTalisman:
                    Debug.Log("luck collected");
                    Quantity = 1 * multiplier;
                    inventory.LuckTalismans += 1 * multiplier;
                    collection.ShowItemGotten(randomItem);
                    break;

                case Item.HPTalisman:
                    Debug.Log("hp collected");
                    Quantity = 1 * multiplier;
                    inventory.HPTalismans += 1 * multiplier;
                    collection.ShowItemGotten(randomItem);
                    break;

                case Item.KeyFragment:
                    Debug.Log("key fragment collected");
                    Quantity = 1;
                    inventory.keyParts += 1;
                    collection.ShowItemGotten(randomItem);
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

    public static T GetRandomEnumValue<T>() where T : Enum
    {
        Array values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(rnd.Next(0, 3));
    }

    public static T GetKey<T>() where T : Enum
    {
        Array values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(5);
    }
}
