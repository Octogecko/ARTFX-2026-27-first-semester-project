using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class TotemHub : MonoBehaviour
{
    [Header("Totems (un par élément)")]
    public Totem[] totems;

    [Header("Fragment de clef")]
    public KeyFragment keyFragment;

    [Header("Cinématique")]
    [Tooltip("CinemachineCamera dédiée : désactivée dans la scène, priorité plus haute que celle du joueur")]
    public GameObject cinematicCamera;
    [Tooltip("Objet vide suivi par la caméra de cinématique")]
    public Transform cinematicTarget;
    public Vector2 focusOffset = new Vector2(0f, 1f);
    public float pauseBeforeReveal = 0.3f;
    public float pauseAfterReveal = 1.2f;
    public float panToFragmentDuration = 1.2f;
    public float shakeStrength = 0.12f;

    [Header("Événements")]
    public UnityEvent onAllTotems;

    private readonly HashSet<Element> done = new HashSet<Element>();
    private readonly Queue<Totem> queue = new Queue<Totem>();
    private PlayerMovement player;
    private CinemachineBrain brain;
    private int revealed;
    private bool running;
    public GameObject[] hideDuringCinematic;
    private readonly List<GameObject> hidden = new List<GameObject>();

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        brain = FindFirstObjectByType<CinemachineBrain>();
        if (cinematicCamera != null) cinematicCamera.SetActive(false);
    }

    // À brancher sur le onSolved de chaque salle (UnityEvent ne gère pas les enums)
    public void CompleteEarth() => Complete(Element.Earth);
    public void CompleteWater() => Complete(Element.Water);
    public void CompleteFire()  => Complete(Element.Fire);
    public void CompleteAir()   => Complete(Element.Air);

    public void Complete(Element element)
    {
        if (!done.Add(element)) return;   // déjà validé

        var totem = System.Array.Find(totems, t => t != null && t.element == element);
        if (totem == null)
        {
            Debug.LogWarning("TotemHub : aucun totem pour " + element);
            done.Remove(element);
            return;
        }

        queue.Enqueue(totem);
        if (!running) StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        running = true;
        if (player != null) player.SetCinematicLock(true);
        HideCovers();                                   

        while (queue.Count > 0)
            yield return Play(queue.Dequeue());

        RestoreCovers();                                
        if (player != null) player.SetCinematicLock(false);
        running = false;
    }

    private void HideCovers()
    {
        hidden.Clear();
        foreach (var g in hideDuringCinematic)
        {
            if (g != null && g.activeSelf)
            {
                g.SetActive(false);
                hidden.Add(g);
            }
        }
    }

    private void RestoreCovers()
    {
        foreach (var g in hidden)
            if (g != null) g.SetActive(true);
        hidden.Clear();
    }
    private IEnumerator Play(Totem totem)
    {
        SetFocus(totem.transform.position + (Vector3)focusOffset);
        if (cinematicCamera != null)
        {
            cinematicCamera.SetActive(true);
            yield return WaitBlend();
        }
        yield return new WaitForSeconds(pauseBeforeReveal);

        yield return RevealWithShake(totem);
        revealed++;
        yield return new WaitForSeconds(pauseAfterReveal);

        // 4e totem : le fragment sort du sol
        if (revealed >= totems.Length && keyFragment != null)
        {
            yield return PanTo(keyFragment.transform.position);
            yield return new WaitForSeconds(pauseBeforeReveal);
            yield return RevealWithShake(keyFragment);
            yield return new WaitForSeconds(pauseAfterReveal);
            onAllTotems?.Invoke();
        }

        if (cinematicCamera != null)
        {
            cinematicCamera.SetActive(false);
            yield return WaitBlend();
        }
    }

    private IEnumerator RevealWithShake(GroundRiser riser)
    {
        StartCoroutine(riser.Reveal());

        Vector3 center = cinematicTarget != null ? cinematicTarget.position : Vector3.zero;
        while (!riser.IsRevealed)
        {
            Shake(center, shakeStrength * (1f - 0.5f * riser.Progress));
            yield return null;
        }

        // petit coup final
        const float thud = 0.25f;
        for (float t = 0f; t < thud; t += Time.deltaTime)
        {
            Shake(center, shakeStrength * 1.8f * (1f - t / thud));
            yield return null;
        }
        if (cinematicTarget != null) cinematicTarget.position = center;
    }

    private void Shake(Vector3 center, float amplitude)
    {
        if (cinematicTarget == null) return;
        cinematicTarget.position = center + (Vector3)(Random.insideUnitCircle * amplitude);
    }

    private void SetFocus(Vector3 pos)
    {
        if (cinematicTarget == null) return;
        cinematicTarget.position = new Vector3(pos.x, pos.y, cinematicTarget.position.z);
    }

    private IEnumerator PanTo(Vector3 to)
    {
        if (cinematicTarget == null) yield break;
        Vector3 from = cinematicTarget.position;
        to.z = from.z;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(panToFragmentDuration, 0.01f))
        {
            cinematicTarget.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        cinematicTarget.position = to;
    }

    // Attend la fin du fondu entre les deux caméras
    private IEnumerator WaitBlend()
    {
        yield return null;
        yield return null;
        if (brain == null) { yield return new WaitForSeconds(1.2f); yield break; }

        float guard = 0f;
        while (brain.IsBlending && guard < 5f)
        {
            guard += Time.deltaTime;
            yield return null;
        }
    }

    // Tests rapides en Play Mode (clic droit sur le composant)
    [ContextMenu("Test Terre")] void TestEarth() => CompleteEarth();
    [ContextMenu("Test Eau")]   void TestWater() => CompleteWater();
    [ContextMenu("Test Feu")]   void TestFire()  => CompleteFire();
    [ContextMenu("Test Air")]   void TestAir()   => CompleteAir();
}
