using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreditsScrip : MonoBehaviour
{
    public Button credit;
    public void ChangeScene()
    {
        SceneManager.LoadScene("CreditsScene");
    }
}
