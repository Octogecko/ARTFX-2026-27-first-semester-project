using System.Collections;
using UnityEngine;

public class WaterValve : MonoBehaviour, IInteraction
{
    [HideInInspector] public WaterPuzzleRoom room;

    public Color offColor = Color.white;
    public Color onColor = Color.green;

    private SpriteRenderer sr;
    private bool isOn;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = offColor;
    }

    void IInteraction.Interact()
    {
        if (room != null && !isOn) room.Press(this);
    }

    public void EnterInteraction()
    {
        InteractionUI.Instance.VisibleInteraction("Turn valve");
    }

    public void ExitInteraction()
    {
        InteractionUI.Instance.HideInteraction();
    }

    public void SetOn(bool value)
    {
        isOn = value;
        if (sr != null) sr.color = value ? onColor : offColor;
    }

    public void Flash(Color c)
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(c));
    }

    private IEnumerator FlashRoutine(Color c)
    {
        if (sr == null) yield break;
        sr.color = c;
        yield return new WaitForSeconds(0.3f);
        sr.color = isOn ? onColor : offColor;
    }
}