using UnityEngine;





public class DoorUnlock : MonoBehaviour
{






    [SerializeField] private Teapot[] teapots;     

    [SerializeField] private Sprite OpenDoor;

     private Sprite ClosedDoor;



    private bool allCorrect;





    

    



    void Start()
    {
        ClosedDoor = GetComponent<SpriteRenderer>().sprite;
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

       
        

        
        if ( allCorrect )
        {
        

            GetComponent<SpriteRenderer>().sprite = OpenDoor;

            GetComponent<Collider2D>().enabled = false;

            Debug.Log ( allCorrect ? "Door unlocked" : "Door locked" );
           

        }

        else
        {
            GetComponent<SpriteRenderer>().sprite = ClosedDoor;

            GetComponent<Collider2D>().enabled = true;

        }



    }







}