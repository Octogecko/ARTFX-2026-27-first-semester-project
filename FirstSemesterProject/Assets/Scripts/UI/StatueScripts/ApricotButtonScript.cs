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
        Debug.Log("1");
        Time.timeScale = 1.0f;
        Debug.Log("2");
        gameObject.SetActive(false);
        Debug.Log("3");
        playerLife.GainHPMax();
        Debug.Log("4");
    }
}
