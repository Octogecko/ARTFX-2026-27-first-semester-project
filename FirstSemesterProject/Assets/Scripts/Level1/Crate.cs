using NUnit.Framework.Internal;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Crate : MonoBehaviour
{
    [SerializeField] CollectedItemScript collection;

    public Image ImageItemCollected;
    public TextMeshProUGUI textOfItem;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Scimitar")
        {
            System.Random rnd = new System.Random();
            GameObject obj = GameObject.Find("Player");
            SC_Player_Stats script = obj.GetComponent<SC_Player_Stats>();
            int Quantity = rnd.Next(10, 20);
            script.Coins += Quantity;
            collection.ShowCrateItem(Quantity);
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Animator>().SetTrigger("Destroy");
            GetComponentInChildren<ParticleSystem>().Play();
        }
    }

    public void DestroyCrate()
    {
        Destroy(gameObject);
    }
}
