using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WaterGoalTotem : GroundRiser
{
    public WaterPuzzleRoom room;
    public string playerTag = "Player";

    private bool shown;

    protected override void Awake()
    {
        base.Awake();   // caché au départ, collider désactivé
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Update()
    {
        // Apparaît une seule fois, quand le puzzle est validé
        if (!shown && room != null && room.PuzzleDone)
        {
            shown = true;
            StartCoroutine(Reveal());
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsRevealed || room == null) return;

        // Le collider touché peut être un enfant du joueur : on remonte à son Rigidbody2D
        var rb = other.attachedRigidbody;
        if (rb == null || !rb.CompareTag(playerTag)) return;

        room.ReachGoal();
    }
}