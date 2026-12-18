using System.Collections;
using UnityEngine;

public static class SoftDisc
{
    private static Texture2D tex;
    private static Sprite spr;

    public static Texture2D Tex { get { if (tex == null) Build(); return tex; } }
    public static Sprite Spr { get { if (spr == null) Build(); return spr; } }

    private static void Build()
    {
        const int n = 64;
        tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        var px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f;
                float dy = (y + 0.5f) / n * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                a = a * a * (3f - 2f * a);
                px[y * n + x] = new Color(1f, 1f, 1f, a);
            }
        tex.SetPixels(px);
        tex.Apply();
        spr = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n); // 1 unité de large
    }
}

[RequireComponent(typeof(SpriteRenderer))]
public abstract class GroundRiser : MonoBehaviour
{
    [Header("Apparition")]
    public float riseDuration = 1.4f;
    [Tooltip("Décalage vertical de départ. 0 pour un totem (pivot en bas)")]
    public float riseOffset = 0f;
    public Color dustColor = new Color(0.62f, 0.58f, 0.5f, 0.85f);

    [Header("Ombre")]
    public bool useShadow = true;
    public Vector2 shadowOffset = new Vector2(0f, -0.02f);

    public bool IsRevealed { get; private set; }
    public float Progress { get; private set; }

    protected SpriteRenderer sr;
    protected Vector3 baseScale;
    protected Vector3 baseLocalPos;   // position locale : suit le parent s'il bouge

    // Position monde de repos (sans le décalage d'animation)
    protected Vector3 RestWorldPos =>
        transform.parent != null ? transform.parent.TransformPoint(baseLocalPos) : baseLocalPos;

    private Collider2D col;
    private SpriteRenderer shadow;
    private Vector2 shadowSize;
    private ParticleSystem dust;
    private bool started;

    protected virtual void Reset() { }

    protected virtual void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        baseScale = transform.localScale;
        baseLocalPos = transform.localPosition;

        BuildShadow();
        BuildDust();

        // Caché au départ
        if (col != null) col.enabled = false;
        sr.enabled = false;
    }

    protected virtual void OnDestroy()
    {
        if (shadow != null) Destroy(shadow.gameObject);
    }

    public IEnumerator Reveal()
    {
        if (started) yield break;
        started = true;

        sr.enabled = true;
        if (shadow != null) shadow.enabled = true;

        float t = 0f, emitAcc = 0f;
        while (t < 1f)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(riseDuration, 0.01f));
            Progress = t;
            ApplyRise(t, EaseOutBack(t));

            if (t < 0.85f)
            {
                emitAcc += 45f * Time.deltaTime;
                int n = (int)emitAcc;
                if (n > 0) { emitAcc -= n; EmitDust(n); }
            }
            yield return null;
        }

        ApplyRise(1f, 1f);
        EmitDust(18);
        if (col != null) col.enabled = true;
        IsRevealed = true;
        OnRevealed();
    }

    protected virtual void OnRevealed() { }

    private void ApplyRise(float t, float e)
    {
        transform.localScale = new Vector3(
            Mathf.LerpUnclamped(baseScale.x * 0.8f, baseScale.x, e),
            baseScale.y * Mathf.Max(0f, e),
            baseScale.z);
        transform.localPosition = baseLocalPos + Vector3.down * riseOffset * (1f - Mathf.Clamp01(e));

        var c = sr.color;
        c.a = Mathf.Clamp01(t * 3f);
        sr.color = c;

        if (shadow != null)
        {
            shadow.transform.position = RestWorldPos + (Vector3)shadowOffset;
            float k = Mathf.Clamp01(e);
            shadow.transform.localScale = new Vector3(shadowSize.x * k, shadowSize.y * k, 1f);
            var sc = shadow.color;
            sc.a = 0.35f * Mathf.Clamp01(t * 2f);
            shadow.color = sc;
        }
    }

    private void BuildShadow()
    {
        if (!useShadow || sr.sprite == null) return;

        var go = new GameObject(name + " Shadow");
        shadow = go.AddComponent<SpriteRenderer>();
        shadow.sprite = SoftDisc.Spr;
        shadow.color = new Color(0f, 0f, 0f, 0f);
        shadow.sortingLayerID = sr.sortingLayerID;
        shadow.sortingOrder = sr.sortingOrder - 1;
        shadow.enabled = false;

        float w = sr.sprite.bounds.size.x * Mathf.Abs(baseScale.x);
        shadowSize = new Vector2(w * 1.15f, w * 0.45f);
        go.transform.position = RestWorldPos + (Vector3)shadowOffset;
        go.transform.localScale = Vector3.zero;
    }

    private void BuildDust()
    {
        var go = new GameObject("Dust");
        go.transform.SetParent(transform, false);

        dust = go.AddComponent<ParticleSystem>();
        var main = dust.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
        main.startColor = dustColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.maxParticles = 200;

        var em = dust.emission;
        em.enabled = false;               // on émet à la main avec Emit()

        float w = sr.sprite != null ? sr.sprite.bounds.size.x * Mathf.Abs(baseScale.x) : 1f;
        var shape = dust.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = w * 0.45f;
        shape.radiusThickness = 0.6f;
        shape.scale = new Vector3(1f, 0.5f, 1f);   // ellipse (vue de dessus)

        var life = dust.colorOverLifetime;
        life.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.15f), new GradientAlphaKey(0f, 1f) });
        life.color = g;

        var size = dust.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f));

        var rend = go.GetComponent<ParticleSystemRenderer>();
        var mat = new Material(Shader.Find("Sprites/Default"));
        mat.mainTexture = SoftDisc.Tex;
        rend.material = mat;
        rend.sortingLayerID = sr.sortingLayerID;
        rend.sortingOrder = sr.sortingOrder + 1;

        dust.Play();
    }

    protected void EmitDust(int count)
    {
        if (dust != null) dust.Emit(count);
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float p = x - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }
}