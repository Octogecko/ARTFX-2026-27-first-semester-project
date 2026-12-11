using UnityEngine;

public class SC_Palace_Lever : MonoBehaviour, IInteraction
{


    [SerializeField] private GameObject Target;
    [SerializeField] private Sprite TargetNewSprite;
    public bool inZoneLever = false;


    void IInteraction.Interact()
    {
        Target.GetComponent<Collider2D>().enabled = false;
        Target.GetComponent<SpriteRenderer>().sprite = TargetNewSprite;
        Time.timeScale = 0;
        InteractionUI.Instance.HideInteraction();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es dans la zone");
            inZoneLever = true;
            InteractionUI.Instance.VisibleInteraction("Activate lever with");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es plus dans la zone");
            inZoneLever = false;
            InteractionUI.Instance.HideInteraction();
        }
    }
    public void EnterInteraction()
    {
        // Called when the player enters the interaction range (empty for now)
    }

    public void ExitInteraction()
    {
        // Called when the player leaves the interaction range (empty for now)
    }
}
