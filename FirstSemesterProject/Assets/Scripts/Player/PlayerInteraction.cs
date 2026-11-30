using Unity.GraphToolkit.Editor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private bool inZone;


    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void Interaction(InputAction.CallbackContext context) //Fonction qui n'est appelée a aucun moment...
    {
        if (context.started && inZone)
        {
            Time.timeScale = 0;
        }
    }
}
