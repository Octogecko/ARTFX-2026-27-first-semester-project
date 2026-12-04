using UnityEngine;
using UnityEngine.UI;

public class BranchButtonScript : MonoBehaviour
{
    public PlayerLife playerLife;

    public void BrancheButton()
    {
        playerLife.HealingCapacityUpgrade();
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}
