using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EarthGoalTotem : MonoBehaviour
{
    public EarthPuzzleRoom room;
    public string playerTag = "Player";

    [Header("Visuel (optionnel)")]
    public SpriteRenderer visual;
    public Color idleColor = new Color(0.6f, 0.6f, 0.6f, 1f);   // éteint
    public Color armedColor = Color.white;                       // chemin ouvert
    public Color activatedColor = new Color(1f, 0.85f, 0.4f, 1f);

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (visual == null) visual = GetComponent<SpriteRenderer>();
        Refresh();
    }

    void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (visual == null || room == null) return;
        visual.color = room.Solved ? activatedColor : (room.PathOpen ? armedColor : idleColor);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (room == null) return;

        // Le collider touché peut être un enfant du joueur : on remonte à son Rigidbody2D
        var rb = other.attachedRigidbody;
        if (rb == null || !rb.CompareTag(playerTag)) return;

        room.ReachGoal();
    }
}