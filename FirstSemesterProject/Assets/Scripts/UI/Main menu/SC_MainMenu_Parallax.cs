using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class SC_MainMenu_Parallax : MonoBehaviour 
{
    public float offsetMultiplier = 1f;
    public float smoothTime = .3f;
    private Vector2 input;

    private Vector3 startPosition;
    private Vector3 velocity;
    private bool IsMoving;

    private void Start()
    {
        startPosition = transform.position;
    }
    private void Update()
    {
        if (IsMoving)
        {
            StopAllCoroutines();
            if (input == Vector2.zero)
            {
                IsMoving = false;
                StartCoroutine(GoBackCenter());
            }
            else
            {
                Vector3 pos = transform.position + (Vector3)input * 0.01f;
                Vector3 ecart = startPosition - pos;
                transform.position = Vector3.SmoothDamp(transform.position, startPosition + (Vector3)input * offsetMultiplier, ref velocity, smoothTime);
            }
        }
    }
    public void OnStickMove(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>().normalized;  
        IsMoving = true;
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
