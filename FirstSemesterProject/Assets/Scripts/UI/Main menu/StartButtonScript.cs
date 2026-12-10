using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartButtonScript : MonoBehaviour
{
    public Button start;
    public void ChangeScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(3);
    }
}
