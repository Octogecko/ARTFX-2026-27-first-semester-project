using UnityEngine;

public class SC_Chest : MonoBehaviour, IInteraction
{
    private enum Item
    {
        Coins,
        HealthTalisman,
        HPTalisman,
        DamageTalisman,
        LuckTalisman
    }


    [SerializeField] Item item;
    [SerializeField] int Quantity;
    [SerializeField] private bool EnableLuckMutiplier;
    [SerializeField] private Sprite OpenedChest;
    private bool IsOpened;

    [Header("Sounds")]
    [SerializeField] private AudioSource OpeningSound;

    void IInteraction.Interact()
    {
        if (!IsOpened)
        {
            SC_Player_Stats PlayerStats = FindAnyObjectByType<SC_Player_Stats>();
            GetComponent<SpriteRenderer>().sprite = OpenedChest;
            int luck;
            if (EnableLuckMutiplier)
            {
                luck = (int)(PlayerStats.LuckPriceByLvlList[PlayerStats.LuckLvl].Strengh * PlayerStats.LuckStrengh);
            
            }
            else
            {
                luck = 1;
            }

            switch (item)
            {
                case Item.Coins:
                PlayerStats.Coins += Quantity * luck;
                break;

            case Item.HealthTalisman:
                PlayerStats.HealTalismans += Quantity * luck;
                break;

            case Item.DamageTalisman:
                PlayerStats.DamageTalismans += Quantity * luck;
                break;

            case Item.LuckTalisman:
                PlayerStats.LuckTalismans += Quantity * luck;
                break;

            case Item.HPTalisman:
                PlayerStats.HPTalismans += Quantity * luck;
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
