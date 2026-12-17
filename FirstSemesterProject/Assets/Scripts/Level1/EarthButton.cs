using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EarthButton : MonoBehaviour
{
    [Tooltip("The 3 platforms controlled by this button")]
    public EarthPlatform[] linkedPlatforms;
    public string playerTag = "Player";

    [Header("Visual")]
    public SpriteRenderer visual;
    public Sprite idleSprite;     // rock_idle
    public Sprite pressedSprite;  // rock_pressed

    [HideInInspector] public EarthPuzzleRoom room;

    private bool occupied;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        SetPressed(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (occupied || !other.CompareTag(playerTag)) return;
        occupied = true;
        SetPressed(true);
        if (room != null) room.Press(this);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        occupied = false; // must step off before the button can be triggered again
        SetPressed(false);
    }

    private void SetPressed(bool pressed)
    {
        if (visual == null) return;
        Sprite s = pressed ? pressedSprite : idleSprite;
        if (s != null) visual.sprite = s;
    }

    public void Toggle()
    {
        foreach (var p in linkedPlatforms) if (p != null) p.Toggle();
    }
}