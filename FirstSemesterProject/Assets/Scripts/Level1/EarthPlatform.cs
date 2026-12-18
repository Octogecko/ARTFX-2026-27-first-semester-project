using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EarthPlatform : MonoBehaviour
{
    [Header("Animation")]
    [Tooltip("Durée de la sortie / rentrée du sol (secondes)")]
    public float riseDuration = 0.6f;
    [Tooltip("Taille de départ (fraction de la taille finale)")]
    [Range(0f, 1f)] public float minScale = 0.7f;
    [Tooltip("Progression à partir de laquelle on peut marcher dessus")]
    [Range(0f, 1f)] public float walkableThreshold = 0.6f;

    [Header("Ombre")]
    public bool useShadow = true;
    public Color shadowColor = new Color(0f, 0f, 0f, 0.4f);
    [Tooltip("Décalage maximal de l'ombre (en unités locales)")]
    public Vector2 shadowOffset = new Vector2(0.06f, -0.12f);

    public bool IsOn { get; private set; }

    private SpriteRenderer sr;
    private SpriteRenderer shadow;
    private Collider2D col;
    private Vector3 baseScale;
    private float t;            // progression 0..1
    private bool inited;

    void Awake() { Init(); }

    private void Init()
    {
        if (inited) return;
        inited = true;

        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
        baseScale = transform.localScale;

        if (useShadow)
        {
            var go = new GameObject("Shadow");
            go.transform.SetParent(transform, false);
            shadow = go.AddComponent<SpriteRenderer>();
            shadow.sprite = sr.sprite;
            shadow.sortingLayerID = sr.sortingLayerID;
            shadow.sortingOrder = sr.sortingOrder - 1;
        }

        Apply();
    }

    public void SetOn(bool on, bool instant = false)
    {
        Init();
        IsOn = on;
        if (instant) { t = on ? 1f : 0f; Apply(); }
    }

    public void Toggle() { SetOn(!IsOn); }

    void Update()
    {
        float target = IsOn ? 1f : 0f;
        if (Mathf.Approximately(t, target)) return;

        t = Mathf.MoveTowards(t, target, Time.deltaTime / Mathf.Max(riseDuration, 0.01f));
        Apply();
    }

    private void Apply()
    {
        // Sortie : dépassement léger puis retour. Rentrée : douce, sans rebond.
        float e = IsOn ? EaseOutBack(t) : t * t * (3f - 2f * t);

        float s = Mathf.LerpUnclamped(minScale, 1f, e);
        transform.localScale = baseScale * s;

        // Le sprite apparaît plus vite que la montée complète
        var c = sr.color;
        c.a = Mathf.Clamp01(t * 2f);
        sr.color = c;

        if (shadow != null)
        {
            var sc = shadowColor;
            sc.a = shadowColor.a * Mathf.Clamp01(t * 2f);
            shadow.color = sc;
            shadow.transform.localPosition = new Vector3(shadowOffset.x * e, shadowOffset.y * e, 0f);
            shadow.gameObject.SetActive(t > 0.001f);
        }

        if (col != null) col.enabled = t > 0.001f;
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float p = x - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }

    // Le joueur est-il posé sur cette plateforme ?
    public bool Contains(Vector2 point)
    {
        Init();
        return IsOn && t >= walkableThreshold && col != null && col.OverlapPoint(point);
    }
}