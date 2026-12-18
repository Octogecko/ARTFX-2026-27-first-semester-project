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
            transform.GetChild(0).gameObject.SetActive(true);

            Debug.Log ( allCorrect ? "Door unlocked" : "Door locked" );
           

        }

        else
        {
            GetComponent<SpriteRenderer>().sprite = ClosedDoor;
            transform.GetChild(0).gameObject.SetActive(false);
            GetComponent<Collider2D>().enabled = true;

        }



    }







}