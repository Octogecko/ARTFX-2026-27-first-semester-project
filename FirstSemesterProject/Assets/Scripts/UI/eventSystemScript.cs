using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class eventSystemScript : MonoBehaviour
{
    public Canvas Canva;
    public Button boutton;
    public EventSystem eventSystem;
        
    public void OpenCanva()
    {
        Time.timeScale = 0;
        gameObject.SetActive(true);
        eventSystem.SetSelectedGameObject(boutton.gameObject);
        Debug.Log("the button on first selected is : " + eventSystem.firstSelectedGameObject);
    }
}
