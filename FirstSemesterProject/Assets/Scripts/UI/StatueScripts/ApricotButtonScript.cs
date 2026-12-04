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
        playerLife.GainHPMax();
        Time.timeScale = 1.0f;
        gameObject.SetActive(false);
    }
}
