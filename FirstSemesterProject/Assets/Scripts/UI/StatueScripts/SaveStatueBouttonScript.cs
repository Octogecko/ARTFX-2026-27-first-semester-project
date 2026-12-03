using UnityEngine;
using UnityEngine.UI;

public class SaveStatueBouttonScript : MonoBehaviour
{
    public Button button;

    public void SavingChangesStatue()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }

    public void SavingGame()
    {
        Debug.Log("partie sauvegardée!");
        SaveController.Instance.SaveGame();
    }
}
