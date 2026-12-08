using UnityEngine;

public class ApricotButtonScript : MonoBehaviour
{
    public PlayerLife playerLife;

    public void ApricotButton()
    {
        playerLife.GainHPMax();
        Time.timeScale = 1.0f;
        gameObject.SetActive(false);
    }
}
