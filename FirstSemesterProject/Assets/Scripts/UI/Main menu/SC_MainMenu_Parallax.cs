using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SC_MainMenu_Parallax : MonoBehaviour 
{
    public float offsetMultiplier = 1f;
    public float smoothTime = .3f;

    private Vector3 startPosition;
    private Vector3 velocity;

    private void Start()
    {
        startPosition = transform.position;
    }

    public void OnStickMove(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        StopAllCoroutines();
        if (input == Vector2.zero)
        {
            StartCoroutine(GoBackCenter());
        }
        else 
        {
            transform.position = Vector3.SmoothDamp(transform.position, startPosition + new Vector3(input.x * offsetMultiplier, input.y * offsetMultiplier, 0), ref velocity, smoothTime);
        }
        

    }

    public IEnumerator GoBackCenter()
    {
        while (transform.position != startPosition)
        {
            transform.position = Vector3.SmoothDamp(transform.position, startPosition, ref velocity, smoothTime);
            yield return new WaitForEndOfFrame();
        }
    }
}
