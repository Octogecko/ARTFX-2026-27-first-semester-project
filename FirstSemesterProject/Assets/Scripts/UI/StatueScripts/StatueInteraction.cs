using UnityEngine;
using UnityEngine.InputSystem;

public class StatueInteraction : MonoBehaviour
{
    public Canvas canvas;
    public bool inZoneS;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StatueInteract()
    {
        if (inZoneS)
        {
            canvas.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es dans la zone");
            inZoneS = true;
            InteractionUI.Instance.VisibleInteraction("Press");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("t'es plus dans la zone");
            inZoneS = false;
            InteractionUI.Instance.HideInteraction();
        }
    }
}
