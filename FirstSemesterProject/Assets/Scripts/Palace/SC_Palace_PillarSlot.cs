using UnityEngine;

public class SC_Palace_PillarSlot : MonoBehaviour
{
    public bool InSlot;
    [SerializeField] private GameObject Target;
    [SerializeField] private Sprite TargetNewSprite;
    void Start()
    {
        
    }

    void Update()
    {
        if (InSlot == true)
        {
            GetComponent<Animator>().SetBool("pillarDown", true);
            Target.GetComponent<SpriteRenderer>().sprite = TargetNewSprite;
        }
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Pillar"))
        {
            InSlot = true;
        }
    }
}
