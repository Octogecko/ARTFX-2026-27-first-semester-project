using UnityEngine;
using UnityEngine.AI;

public class DoorUnlock : MonoBehaviour
{


    
    [SerializeField] private Teapot[] teapots;  

    [SerializeField] private Collider2D doorCollider;   

    [SerializeField] private Collider2D lockCollider;







    private bool opened;


    private Collider2D collider;

    private bool locked = false;





    void Update()
    {
        if ( opened ) return;

        foreach ( Teapot t in teapots )

            if (!t.IsCorrect) return;   

        opened = true;

        if ( doorCollider != null )
        
        GetComponent<Collider2D>().enabled = false;
              
        Debug.Log ("Door unlocked");




       
        if ( opened ) return;

        foreach ( Teapot t in teapots )

            if ( !t.IsCorrect ) return;

        opened = true;

        if ( lockCollider != null )

        GetComponent<Collider2D>().enabled = true;

        Debug.Log ("Door locked");



        
        
    }







    
}


