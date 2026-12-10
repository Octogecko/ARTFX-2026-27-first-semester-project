using System;
using UnityEngine;

public class Crate : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("10");
        if (collision.gameObject.tag == "Scimitar")
        {
            System.Random rnd = new System.Random();
            GameObject obj = GameObject.Find("Player");
            SC_Player_Stats script = obj.GetComponent<SC_Player_Stats>();
            script.Coins += rnd.Next(10, 20);
            Destroy(gameObject);
        }
    }
}
