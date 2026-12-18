using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class KeyFragment : GroundRiser
{
    [Header("Ramassage")]
    public UnityEvent onCollected;
    public float bobHeight = 0.06f;
    public float bobSpeed = 2f;

    private bool collected;

    protected override void Reset()
    {
        base.Reset();
        riseOffset = 0.5f;
        shadowOffset = new Vector2(0f, -0.3f);
    }

    protected override void Awake()
    {
        base.Awake();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Update()
    {
        if (!IsRevealed || collected) return;
        transform.localPosition = baseLocalPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !IsRevealed) return;

        // Remonte au Rigidbody2D du joueur (le collider touché peut être un enfant)
        var rb = other.attachedRigidbody;
        if (rb == null) return;
        var stats = rb.GetComponent<SC_Player_Stats>();
        if (stats == null) return;

        collected = true;
        stats.keyParts++;
        onCollected?.Invoke();
        StartCoroutine(CollectRoutine());
    }

    private IEnumerator CollectRoutine()
    {
        GetComponent<Collider2D>().enabled = false;
        EmitDust(12);

        Vector3 from = transform.position;
        Vector3 s = transform.localScale;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
        {
            float e = t * t;
            transform.position = from + Vector3.up * e * 0.6f;
            transform.localScale = s * (1f + 0.3f * Mathf.Sin(t * Mathf.PI)) * (1f - e);
            var c = sr.color; c.a = 1f - e; sr.color = c;
            yield return null;
        }
        Destroy(gameObject);
    }
}