using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public float lerpDuration = 1f;
    private float lerpTime = 0f;
    private bool goingToRed = true;
    private int hp = 5;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (lerpTime > lerpDuration)
        {
            goingToRed = !goingToRed;
            lerpTime = 0f;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Scimitar") && (hp >= 1))
        {
            Hurt(1);
            float t = lerpTime / lerpDuration;
            Color nique = this.gameObject.GetComponent<SpriteRenderer>().color;
            Color startColor = goingToRed ? Color.red : nique;
            Color endColor = goingToRed ? nique : Color.red;
            spriteRenderer.color = Color.Lerp(startColor, endColor, t);
            lerpTime += Time.deltaTime;
        }
    }
    public void Hurt(int damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
