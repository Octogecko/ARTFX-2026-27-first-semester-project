using Unity.GraphToolkit.Editor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public StatueInteraction interaction;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void Interaction(InputAction.CallbackContext context) 
    {
        if (context.started)
        {
            if (interaction.inZoneS)
            {
                interaction.StatueInteract();
                Time.timeScale = 0;
            }
            else
            {
                ;
            }
            
        }
    }
}
