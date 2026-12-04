using UnityEngine;
using UnityEngine.InputSystem;

public class SC_Parallax_Parent : MonoBehaviour
{

    public void OnStickMove(InputAction.CallbackContext context)
    {
        Debug.Log("b");
        foreach(Transform child in transform)
        {
            if (child.GetComponent<SC_MainMenu_Parallax>())
            {
                child.gameObject.GetComponent<SC_MainMenu_Parallax>().OnStickMove(context);
            }
        }
    }
}
