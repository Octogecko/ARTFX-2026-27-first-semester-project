using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    private static DialogueUI _instance;
    public static DialogueUI Instance
    {
        get
        {
            if (_instance == null) _instance = FindAnyObjectByType<DialogueUI>(FindObjectsInactive.Include);
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(_instance.gameObject);
        }
        _instance = this;
    }

    public void SetDialogueText(string text)
    {
        GetComponent<TextMeshProUGUI>().text = text;
    }

    public void DisplayDialogue(bool enableCanvas)
    {
        transform.parent.gameObject.SetActive(enableCanvas);
    }
}
