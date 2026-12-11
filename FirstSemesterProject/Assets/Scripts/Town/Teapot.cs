using UnityEngine;

public class Teapot : MonoBehaviour, IInteraction
{





    [SerializeField] private Sprite[] sprites;     

    [SerializeField] private int startIndex = 0;  

    [SerializeField] private int correctIndex = 0; 

    private SpriteRenderer spriteRenderer;

    private int index;


    public bool IsCorrect => index == correctIndex;




    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        index = startIndex;

        Apply();
    }








    void Update()
    {
        


    }

    void IInteraction.EnterInteraction()
    {
        
    }

    void IInteraction.ExitInteraction()
    {
      
    }






    void IInteraction.Interact()

    {
        if ( sprites.Length == 0 ) return;

        index = ( index + 1 ) % sprites.Length;

        Apply();
    }






    void Apply()
    {
        if ( sprites.Length > 0 )

            spriteRenderer.sprite = sprites[index];

    }








    
}