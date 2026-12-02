using UnityEngine;
using UnityEngine.InputSystem;

public class SC_Parallax_Parent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
 
    }
    public void OnStickMove(InputAction.CallbackContext context)
    {
        foreach(Transform child in transform)
        {
            child.gameObject.GetComponent<SC_MainMenu_Parallax>().OnStickMove(context);
        }
    }
}
