using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerLife : MonoBehaviour
{
    [SerializeField] private int startingHP;
    private int maxHP;
    [SerializeField] private int maxPotion = 2;

    public Canvas GameOver;
    public GameObject hearts;
    public GameObject heartPrefab;

    public GameObject potions;
    public GameObject potionsPrefab;

    public Animator heartsAnimator;

    public bool left;
    public bool right;


    private int potionImage;
    int potion;

    private SC_Player_Stats PlayerStats;
    private SpriteRenderer spriteRenderer;

    int hp;
    [SerializeField] private bool isInvincible = false;
    [SerializeField] private float timeInvincible = 1.5f;
    [SerializeField] private float flashingSpeed = 0.2f;
    [SerializeField] private ParticleSystem HealVFX;


    public bool isCalled = false;

    void Start()
    {
        maxHP = startingHP;
        hp = maxHP;

        potion = maxPotion;
        potionImage = 1;
        PlayerStats = GetComponent<SC_Player_Stats>();
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    public void UpgradeMaxHP()
    {
        PlayerStats.HPLvl++;
        isCalled = true;
        maxHP += 2;

        Instantiate(heartPrefab, hearts.transform);
        StartCoroutine(HealAnimation(maxHP-hp, hp));
        hp = maxHP;
    }


    public void UseHealCapacity()
    {
        if (hp != maxHP && potion != 0)
        { 
            int healing = Mathf.Clamp(PlayerStats.HealPriceByLvlList[PlayerStats.HealLvl].Strengh, 0, maxHP - hp);
            StartCoroutine(HealAnimation(healing, hp));
            potions.transform.GetChild(potion - 1).GetComponent<Image>().enabled = false;
            HealVFX.Play();
            potion--;
            hp += healing;
        }   

    }

    IEnumerator HealAnimation(int healing, int visualHP)
    {
        Animator heart;
        while (healing != 0)
        {
            if (healing > 1)
            {
                if (visualHP % 2 == 0)
                {
                    heart = hearts.transform.GetChild(visualHP / 2).GetComponent<Animator>();
                    heart.Play("HealFully");
                    healing -= 2;
                    visualHP += 2;
                }
                else
                {
                    heart = hearts.transform.GetChild((visualHP - 1) / 2).GetComponent<Animator>();
                    heart.Play("HealHalf");
                    healing--;
                    visualHP++;
                }
                while (!heart.GetBool("Done"))
                {
                    yield return new WaitForEndOfFrame();
                }
                yield return new WaitForSeconds(heart.GetCurrentAnimatorStateInfo(0).length);
                heart.SetBool("Done", false);
            }
        
            else 
            { 
                if (visualHP % 2 == 0)
                    {
                    heart = hearts.transform.GetChild(visualHP / 2 ).GetComponent<Animator>();
                        heart.Play("HealLeftHalf");
                }
                else
                {
                    heart = hearts.transform.GetChild((visualHP - 1) / 2).GetComponent<Animator>();
                    heart.Play("HealRightHalf");
                }
                healing--;
                visualHP++;
            }
        }
    }

    public void Hurt(int damage)
    {
        if (!isInvincible)
        {
            StartCoroutine(HurtUIAnimation(damage, hp));
            hp -= damage;
            StartCoroutine(DamageInvincibility());

            if (hp <= 0)
            {
                Death();
            }
        }
    }

    IEnumerator HurtUIAnimation(int damage, int visualHP)
    {
        while (damage != 0)
        {
            Animator heart;
            if (damage > 1)
            {
                if (visualHP % 2 == 0)
                {
                    heart = hearts.transform.GetChild(visualHP / 2 - 1).GetComponent<Animator>();
                    heart.Play("DamageFully");
                    damage -= 2;
                    visualHP -= 2;
                }
                else
                {
                    heart = hearts.transform.GetChild((visualHP + 1) / 2 - 1).GetComponent<Animator>();
                    heart.Play("DamageHalf");
                    damage--;
                    visualHP--;
                }
                while (!heart.GetBool("Done"))
                {
                    yield return new WaitForEndOfFrame();
                }
                yield return new WaitForSeconds(heart.GetCurrentAnimatorStateInfo(0).length);
                heart.SetBool("Done", false);
            }
            else
            {
                if (visualHP % 2 == 0)
                {
                    heart = hearts.transform.GetChild(visualHP / 2 - 1).GetComponent<Animator>();
                    heart.Play("DamageRightHalf");
                }
                else
                {
                    heart = hearts.transform.GetChild((visualHP + 1) / 2 - 1).GetComponent<Animator>();
                    Debug.Log(heart.name);
                    heart.Play("DamageLeftHalf");
                }
                damage--;
                visualHP--;
            }

        }
    }

    public void Death()
    {
        GameOver.GetComponent<eventSystemScript>().OpenCanva();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Life"))
        {
            UseHealCapacity();
            collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);
        }
    }

    public int GetHp()
    {
        return hp;
    }

    public int GetPotion()
    {
        return potion;
    }

    public int GetPotionImage()
    {
        return potionImage;
    }

    public void SetPotion(int savedPotion, int savedPotionImage)
    {
        potion = savedPotion;
        potionImage = savedPotionImage;

        for (int i = potions.transform.childCount - 1; i >= 0; i--)
        {
            if (i > potion - 1)
            {
                potions.transform.GetChild(i).transform.GetChild(1).GetComponent<Image>().enabled = false;
                continue;
            }
        }
    }

    /*public void SetHp(int savedHp, int savedHeartImage)
    {
        //Debug.Log(savedHeartImage);
        hp = savedHp;

        for (int i = hearts.transform.childCount - 1; i >= 0; i--)
        {
            if (i > hp - 1)
            {
                hearts.transform.GetChild(i).transform.GetChild(2).GetComponent<Image>().enabled = false;
                hearts.transform.GetChild(i).transform.GetChild(1).GetComponent<Image>().enabled = false;
                continue;
            }

            else
            {
                if (heartImage < 2)
                {
                    hearts.transform.GetChild(i).transform.GetChild(2).GetComponent<Image>().enabled = false;
                }
                break;
            }                        
        }
    }*/

    private IEnumerator DamageInvincibility()
    {
        isInvincible = true;
        float invincibilityTime = 0;
        
        while (invincibilityTime < timeInvincible)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
            yield return new WaitForSeconds(flashingSpeed);
            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(flashingSpeed);
            invincibilityTime += flashingSpeed * 2f;
        }

        isInvincible = false;
    }
}
