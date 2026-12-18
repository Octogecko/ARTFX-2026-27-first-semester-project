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

    [Header("Événements")]
    [Tooltip("Quand les 5 plateformes sont sorties (le chemin est ouvert)")]
    public UnityEvent onPathOpen;
    [Tooltip("Quand le joueur atteint le totem de l'autre côté")]
    public UnityEvent onSolved;

    public bool PathOpen { get; private set; }
    public bool Solved { get; private set; }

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
        // Une fois le chemin ouvert, les boutons ne changent plus rien
        // (sinon un appui pendant la traversée referait disparaître des plateformes)
        if (PathOpen || Solved) return;

        button.Toggle();

        if (AllOn())
        {
            PathOpen = true;
            onPathOpen?.Invoke();
        }
    }

    // Appelé par le totem de l'autre côté
    public void ReachGoal()
    {
        if (!PathOpen || Solved) return;   // le chemin doit avoir été ouvert

        Solved = true;
        onSolved?.Invoke();
    }

    [ContextMenu("Afficher la solution")]
    private void PrintSolution()
    {
        int n = buttons.Length;

        for (int mask = 0; mask < (1 << n); mask++)
        {
            var state = new bool[platforms.Length];
            for (int i = 0; i < platforms.Length; i++) state[i] = platforms[i].IsOn;

            for (int b = 0; b < n; b++)
            {
                if ((mask & (1 << b)) == 0) continue;
                foreach (var p in buttons[b].linkedPlatforms)
                {
                    int idx = System.Array.IndexOf(platforms, p);
                    if (idx >= 0) state[idx] = !state[idx];
                }
            }

            bool allOn = true;
            foreach (var s in state) if (!s) { allOn = false; break; }
            if (!allOn) continue;

            var names = new System.Collections.Generic.List<string>();
            for (int b = 0; b < n; b++)
                if ((mask & (1 << b)) != 0) names.Add(buttons[b].name);

            Debug.Log("Solution : appuyer sur " + (names.Count > 0 ? string.Join(", ", names) : "aucun bouton"));
            return;
        }

        Debug.LogWarning("Aucune solution avec ces liens.");
    }
}