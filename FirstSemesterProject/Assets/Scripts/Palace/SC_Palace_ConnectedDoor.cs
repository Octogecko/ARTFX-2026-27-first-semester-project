using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SC_Palace_ConnectedDoor : MonoBehaviour
{
    [SerializeField] private List<SC_Palace_ConnectedBlock> Blocks;
    public Sprite OpenDoor;


    public void UpdateDoor()
    {
        bool IsOpen = true;
        foreach (SC_Palace_ConnectedBlock block in Blocks)
        {
            if (!block.IsEnable)
            {
                IsOpen = false;
                break;
            }
        }
        if (IsOpen)
        {
            // door open 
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
