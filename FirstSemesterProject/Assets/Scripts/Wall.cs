using UnityEngine;

public class Wall : MonoBehaviour, IGrab
{
    void IGrab.Grabbed(GrapplingHook grapplingHook)
    {
        FindAnyObjectByType<PlayerMovement>().enabled = false;
        grapplingHook.approaching = true;
    }
}
