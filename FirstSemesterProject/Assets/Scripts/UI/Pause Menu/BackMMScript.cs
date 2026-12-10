using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackMMScript : MonoBehaviour
{
    public Button mainMenu;
    public void ChangeScene()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
