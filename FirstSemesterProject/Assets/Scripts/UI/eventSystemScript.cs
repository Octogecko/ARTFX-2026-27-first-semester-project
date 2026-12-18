using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class eventSystemScript : MonoBehaviour
{
    public Canvas Canva;
    public Button boutton;
    public EventSystem eventSystem; // optional: falls back to EventSystem.current

    // Shared state so other scripts (the statue) know the UI is open or just closed
    public static bool IsOpen { get; private set; }
    public static float LastCloseTime { get; private set; } = -10f;

    public void OpenCanva()
    {
        if (IsOpen) return;
        IsOpen = true;

        Time.timeScale = 0;
        Canva.gameObject.SetActive(true);

        EventSystem es = eventSystem != null ? eventSystem : EventSystem.current;

        if (es == null)
        {
            Debug.LogError("No EventSystem in the scene. Add one via GameObject > UI > Event System.", this);
            return;
        }

        if (boutton == null)
        {
            Debug.LogError("'boutton' is not assigned in the Inspector.", this);
            return;
        }

        es.SetSelectedGameObject(boutton.gameObject);
    }

    // Hook this to your close/resume button's OnClick
    public void CloseCanva()
    {
        EventSystem es = eventSystem != null ? eventSystem : EventSystem.current;
        es.SetSelectedGameObject(null);
        Canva.gameObject.SetActive(false);
        Time.timeScale = 1;

        IsOpen = false;
        LastCloseTime = Time.unscaledTime;
    }

    // Safety: reset static state when the scene reloads / play mode restarts
    private void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1;
    }
}