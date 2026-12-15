using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnteringMainMenu : MonoBehaviour
{
    public Image blackScreen;
    bool goFade = false;
    [SerializeField] private string NextScene;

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

    /*public IEnumerator FadingScreen(Animator animator, string state)
     {
         animator.Play(state);
         yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName(state));
         yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0));

         //gameObject.transform.GetChild(0).GetComponent<Animator>().Play("BlackScreenFade");
     }*/

    public void ChangeScene()
    {
        SceneManager.LoadScene(NextScene);
    }
}
