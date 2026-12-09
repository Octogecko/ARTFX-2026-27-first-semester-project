using UnityEngine;

public class DoorUnlock : MonoBehaviour
{
    [SerializeField] private Teapot[] teapots;  

    [SerializeField] private Collider2D doorCollider;   

    private bool opened;


    void Update()
    {
        if (opened) return;

        foreach (Teapot t in teapots)

            if (!t.IsCorrect) return;   

        opened = true;

        if (doorCollider != null)

            Destroy(doorCollider);      

        Debug.Log("Door unlocked");
    }



    
}