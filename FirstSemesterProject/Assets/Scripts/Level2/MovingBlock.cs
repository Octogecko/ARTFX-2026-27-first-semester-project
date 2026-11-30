using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class MovingBlock : MonoBehaviour
{

    [SerializeField] bool grabbed;

    [SerializeField] bool dragging;

    public float weight = 1f;

    public float speed = 1f;

    fuck this shit idkkkkkkkkkkkk
  
    private void Start()
    {
        dragging = false;

        grabbed = false;
    }

   
   private void Update()
    {
        if ( dragging = true )
        {
            grabbed = true;

            dragging = weight > 0f && speed < 0f;

            transform.position = Vector2.zero;
            
        }

       
    }
}
