using UnityEngine;

public class SC_Chest : MonoBehaviour, IInteraction
{

    [SerializeField] private GameObject Item;
    [SerializeField] private bool EnableLuckMutiplier;
    [SerializeField] private Sprite OpenedChest;

    [Header("Sounds")]
    [SerializeField] private AudioSource OpeningSound;

    void IInteraction.Interact()
    {
        GetComponent<SpriteRenderer>().sprite = OpenedChest;
        if (EnableLuckMutiplier)
        {
            for (int i = 0; i > 0; i++) // change i > multiplier
            {
               GameObject NewItem = Instantiate(Item, transform.position, transform.rotation);

            }
        }
        else
        {

        }
    }
    void IInteraction.EnterInteraction()
    {
        //InteractionUI.Instance.VisibleInteraction(interactionName);
    }

    void IInteraction.ExitInteraction()
    {
        //InteractionUI.Instance.HideInteraction();
    }
}
