using UnityEngine;

public class LayerModifier : MonoBehaviour
{
    [SerializeField] private LayerLevel layerName;
    private int layer;

    private void Start()
    {
        switch (layerName)
        {
            case LayerLevel.first:
                layer = LayerMask.NameToLayer("Layer1");
                break;
            case LayerLevel.second:
                layer = LayerMask.NameToLayer("Layer2");
                break;
            case LayerLevel.third:
                layer = LayerMask.NameToLayer("Layer3");
                break;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
         if (collision.CompareTag("Player") && collision.gameObject.layer == 10)
        {
            collision.gameObject.layer = LayerMask.NameToLayer("Layer2");
            //collision.excludeLayers = 10; 
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision.gameObject.layer == 10)
        {
            collision.gameObject.layer = LayerMask.NameToLayer("Layer2");
            //collision.excludeLayers = 10; 
        }
    }

     private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")&& collision.gameObject.layer == 11)
        {
            collision.gameObject.layer = LayerMask.NameToLayer("Layer1");
            //collision.excludeLayers = 11; 
        }
    }
    
    


    private enum LayerLevel
    {
        first,
        second,
        third
    }
}
