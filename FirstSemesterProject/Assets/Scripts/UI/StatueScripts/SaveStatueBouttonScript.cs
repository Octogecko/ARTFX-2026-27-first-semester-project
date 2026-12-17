using UnityEngine;
using UnityEngine.UI;

public class SaveStatueBouttonScript : MonoBehaviour
{
    public Button button;

    public void SavingChangesStatue()
    {
        SavingGame();
        Time.timeScale = 1;
        GoBackToGame(); 
    }
    private void GoBackToGame()
    {
        Time.timeScale = 1.0f;

        foreach (StatueInteraction i in FindObjectsByType<StatueInteraction>())
        {
            i.isOpening = false;
        }
        InteractionUI.Instance.VisibleInteraction(FindAnyObjectByType<StatueInteraction>().promptText);
        GetComponentInParent<Canvas>().TryGetComponent(out eventSystemScript ui);
        ui.CloseCanva();
    }
    public void SavingGame()
    {
        Debug.Log("partie sauvegardée!");
        SaveController.Instance.SaveGame();
    }
}
