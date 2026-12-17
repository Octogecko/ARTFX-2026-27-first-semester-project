using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public StatueInteraction interaction;

    public void OnInteraction(InputAction.CallbackContext context) 
    {
        if (context.started)
        {
            if (interaction.inZoneStatue)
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
