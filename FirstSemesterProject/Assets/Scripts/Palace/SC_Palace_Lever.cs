using UnityEngine;

public class SC_Palace_Lever : MonoBehaviour, IInteraction
{

    [SerializeField] private GameObject Target;
    [SerializeField] private Sprite TargetNewSprite;


    void IInteraction.Interact()
    {
        Target.GetComponent<Collider2D>().enabled = false;
        Target.GetComponent<SpriteRenderer>().sprite = TargetNewSprite;
    }
}
