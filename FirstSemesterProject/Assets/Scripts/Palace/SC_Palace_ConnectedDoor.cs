using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SC_Palace_ConnectedDoor : MonoBehaviour
{
    [SerializeField] private List<SC_Palace_ConnectedBlock> Blocks;
    public Sprite OpenDoor;
    bool IsOpen = false;


    public void UpdateDoor()
    {
        foreach (SC_Palace_ConnectedBlock block in Blocks)
        {
            if (!block.IsEnable)
            {
                IsOpen = false;
                break;
            }
        IsOpen = true;
        }
        if (IsOpen)
        {
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().sprite = OpenDoor;
            GetComponent<BoxCollider2D>().enabled = false;
        }
        else
        {
            GetComponent<Collider2D>().enabled = true;
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
