using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D))]
public class WaterPuzzleRoom : MonoBehaviour
{
    [Header("Puzzle")]
    [Tooltip("Les vannes dans le BON ordre de résolution")]
    public WaterValve[] solutionOrder;
    public string playerTag = "Player";

    [Header("Eau")]
    public Color waterColor = new Color(0.2f, 0.5f, 1f, 0.45f);
    public float riseSpeed = 0.02f;       // fraction de la pièce par seconde (0.02 = 50 s pour tout remplir)
    public float wrongPenalty = 0.15f;    // l'eau monte de ça en cas d'erreur
    public float correctRelief = 0.08f;   // l'eau baisse de ça pour une bonne vanne
    public float drainDuration = 6f;      // vidange finale
    public string sortingLayerName = "Default";
    public int sortingOrder = 50;

    [Header("Joueur")]
    [Range(0.1f, 1f)] public float slowFactor = 0.6f;
    public Transform respawnPoint;        // où revenir en cas d'échec

    [Header("Récompense")]
    public GameObject reward;
    public UnityEvent onSolved;

    public float SpeedMultiplier => submerged ? slowFactor : 1f;

    private BoxCollider2D zone;
    private Transform water;
    private Transform player;
    private float level;
    private int progress;
    private bool started, solved, draining, submerged;

    void Awake()
    {
        zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true;

        var go = new GameObject("Water");
        go.transform.SetParent(transform, false);
        water = go.transform;

        var tex = Texture2D.whiteTexture;
        var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                                   new Vector2(0.5f, 0.5f), tex.width);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = waterColor;
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = sortingOrder;

        foreach (var v in solutionOrder) v.room = this;
        if (reward != null) reward.SetActive(false);
        SetLevel(0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        player = other.transform;
        if (!started && !solved) started = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag)) { player = null; submerged = false; }
    }

    void Update()
    {
        if (started && !solved)
        {
            SetLevel(level + riseSpeed * Time.deltaTime);
            if (level >= 1f) Fail();
        }

        if (player != null)
        {
            Bounds b = zone.bounds;
            submerged = level > 0.01f && player.position.y <= b.min.y + b.size.y * level;
        }
    }

    // Appelé par les vannes
    public void Press(WaterValve valve)
    {
        if (!started || solved || draining) return;

        if (valve == solutionOrder[progress])
        {
            valve.SetOn(true);
            progress++;
            SetLevel(level - correctRelief);

            if (progress >= solutionOrder.Length) StartCoroutine(SolveRoutine());
        }
        else
        {
            foreach (var v in solutionOrder) v.SetOn(false);
            valve.Flash(Color.red);
            progress = 0;
            SetLevel(level + wrongPenalty);
            if (level >= 1f) Fail();
        }
    }

    private IEnumerator SolveRoutine()
    {
        solved = true;
        draining = true;
        float from = level, t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(drainDuration, 0.01f);
            SetLevel(Mathf.Lerp(from, 0f, t));
            yield return null;
        }
        SetLevel(0f);
        draining = false;

        if (reward != null) reward.SetActive(true);
        onSolved?.Invoke();
    }

    private void Fail()
    {
        foreach (var v in solutionOrder) v.SetOn(false);
        progress = 0;
        started = false;
        SetLevel(0f);

        if (respawnPoint != null && player != null)
            player.position = respawnPoint.position;
    }

    private void SetLevel(float value)
    {
        level = Mathf.Clamp01(value);
        Bounds b = zone.bounds;
        float h = b.size.y * level;

        water.position = new Vector3(b.center.x, b.min.y + h / 2f, 0f);
        water.localScale = new Vector3(b.size.x / transform.lossyScale.x,
                                       Mathf.Max(h, 0.0001f) / transform.lossyScale.y, 1f);
        water.gameObject.SetActive(level > 0.001f);
    }
}