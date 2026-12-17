using UnityEngine;
using UnityEngine.UI;

public class FadingInMainMenu : MonoBehaviour
{
    public Image controllers;
    public Image blackScreen;

    void Start()
    {
        Invoke("FadingIn", 10f);
    }

    public void FadingIn()
    {
        Debug.Log("You go into fade mode.");
        Color couleur = blackScreen.color;
        Color controllerColor = controllers.color;
        controllerColor.a = Mathf.MoveTowards(controllerColor.a, 0f, Time.deltaTime / 1.5f);
        couleur.a = Mathf.MoveTowards(couleur.a, 0f, Time.deltaTime / 1.5f);
        blackScreen.color = couleur;
        controllers.color = controllerColor;
        Debug.Log(couleur.a);
        Debug.Log(controllerColor.a);
    }
}
 