using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SC_Palace_ConnectedDoor : MonoBehaviour
{
    [SerializeField] private List<SC_Palace_ConnectedBlock> Blocks;
    public Sprite OpenDoor;
    private Sprite CloseDoor;


    private void Start()
    {
        CloseDoor = GetComponent<SpriteRenderer>().sprite;
    }
    public void UpdateDoor()
    {
    bool IsOpen = true;
        Debug.Log("a");
        foreach (SC_Palace_ConnectedBlock block in Blocks)
        {
            Debug.Log("aa");
            if (!block.IsEnable)
            {
                IsOpen = false;
                break;
            }
        }
        if (IsOpen)
        {
            Debug.Log("aaa");
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().sprite = OpenDoor;
        }
        else
        {
            GetComponent<Collider2D>().enabled = true;
            GetComponent<SpriteRenderer>().sprite = CloseDoor;
        }
    }
}
