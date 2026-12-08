using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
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

    //List<Image> heart = new List<Image>();
    //List<List<Image>> listHearts = new List<List<Image>>();

    private int potionImage;
    int potion;

    private int baseHealing; 

    private int heartImage;
    int hp;


    public List<int> PlayerHealingStrenghList;
    public int PlayerHealingStrengh;

    public bool isCalled = false;
    void Start()
    {
        /*Debug.Log("childCount: " + hearts.transform.childCount);
        for (int i = 0; i < hearts.transform.childCount; i++)
        {
            // add heart in heart liste
            var child = hearts.transform.GetChild(i);
            Debug.Log(child);
            for (int j = 0;  j < child.childCount; j++)
            {
                Image image = child.GetChild(j).GetComponent<Image>();
                listHearts[i].Add(image);
                heart.Add(image);
            }
            listHearts.Add(heart);
        }
        hp = listHearts.Count;

        heartImage = heart.Count * listHearts.Count;
        Debug.Log("Il y a " + listHearts.Count + " listes dans listHeart.");
        Debug.Log("Il y a " + heart.Count + " d'elements images dans une liste heart");
        Debug.Log("il y a en tout " + heartImage + " images.");*/


        //Ce qu'il faut faire pour la prochaine fois pour le player life (je n'en peux plus) 
        // Dans ce start faire avec le load -> recupérer l'état des coeur en fonction des hp et du coup ou on en est avec "heartImage". -> a voir plus tard pour savoir comment l'implémenter... Sinon je vais crashout...
        maxHP = startingHP;
        hp = maxHP;
        heartImage = 2;

        potion = maxPotion;
        potionImage = 1;

        baseHealing = 1;
    }

    public void GainHPMax()
    {
        isCalled = true;
        GameObject newHeart = Instantiate(heartPrefab, hearts.transform);
        maxHP += 2;
        StartCoroutine(HealAllHp());




    }
    IEnumerator HealAllHp()
    {
        while (hp!= maxHP)
        {
            Animator heart;
            if (hp % 2 == 0)
            {
                heart = hearts.transform.GetChild(hp / 2).GetComponent<Animator>();
                heart.Play("HealFully");
                hp += 2;
            }
            else
            {
                heart = hearts.transform.GetChild((hp + 1) / 2).GetComponent<Animator>();
                heart.Play("HealHalf");
                hp++;
            }
            while (!heart.GetBool("Done"))
            {
                yield return new WaitForEndOfFrame();
            }
            heart.SetBool("Done", false);
        }
    }

    public void HealingCapacityUpgrade()
    {
        for (int i = potion - 1; i<= maxPotion - 1; i++)
        {
            if (potionImage != 1)
            {
                potions.transform.GetChild(potion).transform.GetChild(potionImage).GetComponent<Image>().enabled = true;
            }

            else if (potionImage == 1)
            {
                potion += 1;
                potionImage = 0;
            }
        }
        baseHealing += 1;
        Debug.Log("Healing is now " +  baseHealing + " half of hearts");
    }

    public void HealGainHPMax()
    {
        if (heartImage == 2 && hp == maxHP)
            return;

        for (int i = 0; i <= baseHealing - 1; i++)
        {
            heartImage += baseHealing;
            potionImage -= 1;

            if (heartImage > 2)
            {
                hp += 1;
                heartImage = 1;
            }

            hearts.transform.GetChild(hp - 1).transform.GetChild(heartImage).GetComponent<Image>().enabled = true;
            isCalled = false;
        }        
    }

    public void Heal()
    {
        int healing = Mathf.Clamp(PlayerHealingStrenghList[PlayerHealingStrengh], 0, maxHP - hp);
        StartCoroutine(HealAnimation(healing, hp));
        hp += healing;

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
        StartCoroutine(HurtUIAnimation(damage, hp));
        hp -= damage;

        if (hp <= 0)
        {
            Death();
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Heal();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Life"))
        {
            Heal();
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

    public int GetHeartImage()
    {
        return heartImage;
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

    public void SetHp(int savedHp, int savedHeartImage)
    {
        //Debug.Log(savedHeartImage);
        hp = savedHp;
        heartImage = savedHeartImage;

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
    }
}
