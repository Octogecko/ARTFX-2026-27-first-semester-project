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

    void IInteraction.EnterInteraction()
    {
        Debug.Log("t'es dans la zone");
        inZoneLever = true;
        InteractionUI.Instance.VisibleInteraction("Activate");
    }

    void IInteraction.ExitInteraction()
    {
        Debug.Log("t'es plus dans la zone");
        inZoneLever = false;
        InteractionUI.Instance.HideInteraction();
    }


}
