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
    public float riseSpeed = 0.02f;
    public float wrongPenalty = 0.15f;
    public float correctRelief = 0.08f;
    public float drainDuration = 6f;
    public string sortingLayerName = "Default";
    public int sortingOrder = 50;

    [Header("Joueur")]
    [Range(0.1f, 1f)] public float slowFactor = 0.6f;
    [Tooltip("Niveau (0-1) à partir duquel le joueur est ralenti")]
    [Range(0f, 1f)] public float slowThreshold = 0.4f;

    [Header("Événements")]
    [Tooltip("Quand les vannes sont résolues et l'eau vidée (le petit totem apparaît)")]
    public UnityEvent onPuzzleDone;
    [Tooltip("Quand le joueur atteint le petit totem")]
    public UnityEvent onSolved;

    public float SpeedMultiplier => submerged ? slowFactor : 1f;
    public bool PuzzleDone { get; private set; }
    public bool Solved { get; private set; }

    private BoxCollider2D zone;
    private Transform water;
    private SpriteRenderer waterRenderer;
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
        waterRenderer = go.AddComponent<SpriteRenderer>();
        waterRenderer.sprite = sprite;
        waterRenderer.color = new Color(waterColor.r, waterColor.g, waterColor.b, 0f);
        waterRenderer.sortingLayerName = sortingLayerName;
        waterRenderer.sortingOrder = sortingOrder;

        // L'eau couvre toute la zone, une fois pour toutes
        Bounds b = zone.bounds;
        water.position = new Vector3(b.center.x, b.center.y, 0f);
        water.localScale = new Vector3(b.size.x / transform.lossyScale.x,
                                       b.size.y / transform.lossyScale.y, 1f);

        foreach (var v in solutionOrder) v.room = this;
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

        submerged = player != null && level > slowThreshold;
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

        // Le puzzle est fini : le petit totem peut apparaître
        PuzzleDone = true;
        onPuzzleDone?.Invoke();
    }

    // Appelé par le petit totem
    public void ReachGoal()
    {
        if (!PuzzleDone || Solved) return;

        Solved = true;
        onSolved?.Invoke();
    }

    private void Fail()
    {
        foreach (var v in solutionOrder) v.SetOn(false);
        progress = 0;
        started = false;
        SetLevel(0f);
    }

    private void SetLevel(float value)
    {
        level = Mathf.Clamp01(value);

        var c = waterColor;
        c.a = waterColor.a * level;   // alpha max = celui défini dans l'inspecteur
        waterRenderer.color = c;
        water.gameObject.SetActive(level > 0.001f);
    }
}