using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GoToCredit : MonoBehaviour
{
    public Image blackScreen;
    bool goFade = false;

    public void ScreenFade()
    {
        goFade = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ScreenFade();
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
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene("CreditsScene");
    }
}
