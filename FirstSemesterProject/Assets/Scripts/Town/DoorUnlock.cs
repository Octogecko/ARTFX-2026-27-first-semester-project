using UnityEngine;





public class DoorUnlock : MonoBehaviour
{






    [SerializeField] private Teapot[] teapots;     



    [SerializeField] private Collider2D doorCollider; 



    private bool wasUnlocked;

    private bool allCorrect;



    void Start()
    {
        


    }




    void Update()
    {
        bool allCorrect = true;

        foreach ( Teapot t in teapots )
        {
            if ( !t.IsCorrect )
            {
                allCorrect = false;

                break;
            }
        }

       
        if (doorCollider != null)


            doorCollider.enabled = !allCorrect;

        
        if ( allCorrect != wasUnlocked )
        {
            wasUnlocked = allCorrect;

            Debug.Log ( allCorrect ? "Door unlocked" : "Door locked" );
           

        }



    }







}