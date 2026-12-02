using UnityEngine;

public class ApricotButtonScript : MonoBehaviour
{
    public PlayerLife playerLife;
    void Start()
    {

    }

    void Update()
    {

    }

    public void ApricotButton()
    {
        Time.timeScale = 1.0f;
        gameObject.SetActive(false);
        playerLife.GainHPMax();
    }
}
