using UnityEngine;

public class ApricotButtonScript : MonoBehaviour
{
    public PlayerLife playerLife;

    public void ApricotButton()
    {
        playerLife.UpgradeMaxHP();
        QuitInterfaceApricot();
    }

    public void QuitInterfaceApricot()
    {
        Time.timeScale = 1.0f;
        gameObject.SetActive(false);
    }
}
