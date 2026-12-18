using UnityEngine;

public class TimeResetMainMenu : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1.0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        
    }
}
