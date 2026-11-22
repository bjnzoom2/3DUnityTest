using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    static public UIHandler instance;

    [SerializeField] private TextMeshProUGUI interactText;

    [SerializeField] private GameObject player;
    private PlayerAction actions;

    [SerializeField] private GameObject dialoguePanel;
    private RectTransform dialogueRect;
    [SerializeField] private Image dialogueImage;
    [SerializeField] private TextMeshProUGUI dialogueText;

    private Vector2 targetDialoguePos = new();
    private Vector2 baseDialoguePos = new();
    private Vector2 hiddenDialoguePos = new();
    private Vector2 dialogueVelo = new();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        dialogueRect = dialoguePanel.GetComponent<RectTransform>();

        baseDialoguePos = dialogueRect.anchoredPosition;
        hiddenDialoguePos = new(0.0f, -1080.0f);
        targetDialoguePos = hiddenDialoguePos;
        dialogueRect.anchoredPosition = hiddenDialoguePos;
    }

    private void Start()
    {
        actions = player.GetComponent<PlayerAction>();
    }

    private void Update()
    {
        interactText.alpha = (actions.hitInteractable) ? 1.0f : 0.0f;
        interactText.text = actions.interactText;

        dialogueRect.anchoredPosition = Vector2.SmoothDamp(dialogueRect.anchoredPosition, targetDialoguePos, ref dialogueVelo, 0.2f);
    }

    public void ShowDialogueBox(string _text, Sprite _image)
    {
        dialogueText.maxVisibleCharacters = 0;

        targetDialoguePos = baseDialoguePos;
        dialogueText.text = _text;
        dialogueImage.sprite = (_image != null) ? _image : null;
        StartCoroutine(TextIncrement());
    }

    public void HideDialogueBox()
    {
        targetDialoguePos = hiddenDialoguePos;
    }

    private IEnumerator TextIncrement()
    {
        yield return new WaitForSeconds(0.2f);

        while (dialogueText.maxVisibleCharacters < dialogueText.text.Length)
        {
            dialogueText.maxVisibleCharacters++;
            yield return new WaitForSeconds(0.03f);
        }
    }
}
