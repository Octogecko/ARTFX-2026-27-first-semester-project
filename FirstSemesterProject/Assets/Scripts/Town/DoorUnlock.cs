using UnityEngine;

public class DoorUnlock : MonoBehaviour
{


    
    [SerializeField] private Teapot[] teapots;  


    [SerializeField] private Collider2D doorCollider;   






    private bool opened;


    private Collider2D collider;






    void Update()
    {
        if (opened) return;

        foreach (Teapot t in teapots)

            if (!t.IsCorrect) return;   

        opened = true;

        if (doorCollider != null)
        
        GetComponent<Collider2D>().enabled = false;
              
        Debug.Log ("Door unlocked");


        foreach (Teapot t in teapots)

        if (GetComponent<Collider2D>().enabled = false && !t.IsCorrect) return;

        GetComponent<Collider2D>().enabled = true;
        Debug.Log ("Door locked");
    

        
        
    }







    
}


