using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class bossArena : MonoBehaviour
{
    public GameObject Player;
    public event EventHandler OnPlayerEnterTrigger;
    public bool inArena = false;


    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player inside the arena");
            OnPlayerEnterTrigger?.Invoke(this, EventArgs.Empty);
            inArena = true;

        }
        
    }
}
