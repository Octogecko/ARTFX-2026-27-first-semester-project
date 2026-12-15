using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartButtonScript : MonoBehaviour
{

    public Image blackScreen;
    public Button start;
    bool goFade = false;

    public void ScreenFade()
    {
        goFade = true;
    }

    private void Update()
    {
        if (!goFade)
        {
            return;
        }
        Color color = blackScreen.color;
        color.a = Mathf.MoveTowards(color.a, 1f, Time.deltaTime / 1.5f);
        blackScreen.color = color;
        if (color.a > 1f)
        {
            goFade = false;
        }
        Invoke("ChangeScene", 2.0f);
    }
    public void ChangeScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Desert 1");
    }
}
