using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EnteringMainMenu : MonoBehaviour, IInteraction
{
    public Button enterMainMenu;
    public Animator animator;

    public IEnumerator FadingScreen(Animator animator, string state)
    {
        animator.Play(state);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName(state));
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0));

        gameObject.transform.GetChild(0).GetComponent<Animator>().Play("BlackScreenFade");
    }

    void IInteraction.Interact()
    {
        //Lancement de l'animation
        StartCoroutine(FadingScreen(animator, "METTRE LE NOM DE L'ETAT DE L'ANIM"));
        SceneManager.LoadScene("Main menu");
    }

}
