using UnityEngine;
using UnityEngine.UI;

public class SaveStatueBouttonScript : MonoBehaviour
{
    public Button button;

    public void SavingChangesStatue()
    {
        SavingGame();
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }

    public void SavingGame()
    {
        Debug.Log("partie sauvegardée!");
        SaveController.Instance.SaveGame();
    }
}
