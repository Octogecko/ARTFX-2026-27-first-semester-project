using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnteringMainMenu : MonoBehaviour
{
    public Image blackScreen;

    public void ScreenFade()
    {
        Invoke("GoBlack", 1f);
    }

    /*public IEnumerator FadingScreen(Animator animator, string state)
     {
         animator.Play(state);
         yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName(state));
         yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0));

         //gameObject.transform.GetChild(0).GetComponent<Animator>().Play("BlackScreenFade");
     }*/

    public void GoBlack()
    {
        blackScreen.color = new Color(0, 0, 0, Mathf.MoveTowards(blackScreen.GetComponent<Image>().color.a, 1f, Time.deltaTime / 1.5f));
        SceneManager.LoadScene("Main menu");
    }
}
