using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D))]
public class EarthPuzzleRoom : MonoBehaviour
{
    [Header("Puzzle")]
    public EarthPlatform[] platforms;   // les 5 plateformes
    public EarthButton[] buttons;       // les 5 boutons

    [Header("Départ")]
    [Tooltip("Toutes les plateformes cachées au départ (sinon état mélangé)")]
    public bool startHidden = true;
    [Tooltip("Si startHidden est désactivé : mélange l'état de départ (toujours résoluble)")]
    public bool scrambleOnStart = true;

    [Header("Récompense")]
    public UnityEvent onSolved;

    private bool solved;

    void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
        foreach (var b in buttons) b.room = this;
    }

    void Start()
    {
        if (startHidden)
        {
            foreach (var p in platforms) p.SetOn(false, true);
            return;
        }

        foreach (var p in platforms) p.SetOn(true, true);
        if (scrambleOnStart) Scramble();
    }

    private void Scramble()
    {
        if (buttons.Length == 0) return;

        // Appuis aléatoires = toujours atteignable donc résoluble
        int guard = 0;
        do
        {
            int presses = Random.Range(3, 7);
            for (int i = 0; i < presses; i++)
                buttons[Random.Range(0, buttons.Length)].Toggle();
            guard++;
        }
        while (AllOn() && guard < 20);

        foreach (var p in platforms) p.SetOn(p.IsOn, true); // applique sans animation
    }

    private bool AllOn()
    {
        foreach (var p in platforms) if (!p.IsOn) return false;
        return true;
    }

    // Appelé par les boutons
    public void Press(EarthButton button)
    {
        if (solved) return;

        button.Toggle();

        if (AllOn())
        {
            solved = true;
            onSolved?.Invoke();
        }
    }
}