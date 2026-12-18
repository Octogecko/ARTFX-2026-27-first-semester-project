using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class GoalTotem : MonoBehaviour
{
    public string playerTag = "Player";

    [Tooltip("Décoche si un puzzle doit d'abord débloquer le totem (appelle alors Unlock())")]
    public bool startUnlocked = true;

    [Header("Visuel (optionnel)")]
    public SpriteRenderer visual;
    public Color lockedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
    public Color unlockedColor = Color.white;
    public Color activatedColor = new Color(1f, 0.85f, 0.4f, 1f);

    public UnityEvent onActivated;

    public bool Unlocked { get; private set; }
    public bool Activated { get; private set; }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (visual == null) visual = GetComponent<SpriteRenderer>();
        Unlocked = startUnlocked;
        Refresh();
    }

    // Pour plus tard : un puzzle pourra appeler Unlock() (par exemple depuis un UnityEvent)
    public void Unlock()
    {
        Unlocked = true;
        Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!Unlocked || Activated) return;

        // Le collider touché peut être un enfant du joueur : on remonte à son Rigidbody2D
        var rb = other.attachedRigidbody;
        if (rb == null || !rb.CompareTag(playerTag)) return;

        Activated = true;
        Refresh();
        onActivated?.Invoke();
    }

    private void Refresh()
    {
        if (visual == null) return;
        visual.color = Activated ? activatedColor : (Unlocked ? unlockedColor : lockedColor);
    }
}