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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.layer = layer;
        }
    }

    private enum LayerLevel
    {
        first,
        second,
        third
    }
}
