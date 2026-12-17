using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FovZone : MonoBehaviour
{
    [Header("Références")]
    public GameObject fovObject;          // l'objet enfant "FOV" qui porte FieldOfView2D

    [Header("Options")]
    public string playerTag = "Player";
    public bool disableOnExit = true;     // true = le FOV s'éteint en sortant de la zone
    public bool startDisabled = true;     // le FOV est éteint au lancement

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (fovObject != null && startDisabled)
            fovObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        SetFov(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!disableOnExit || !other.CompareTag(playerTag)) return;
        SetFov(false);
    }

    private void SetFov(bool active)
    {
        if (fovObject != null)
            fovObject.SetActive(active);
    }
}