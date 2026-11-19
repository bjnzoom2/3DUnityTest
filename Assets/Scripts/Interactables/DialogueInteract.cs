using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class DialogueInteract : MonoBehaviour, IInteractable
{
    public bool Toggle => false;
    public virtual string InteractText { get; set; } = "E to Talk";
    protected List<string> dialogueLines = new();
    protected int index = 0;
    [SerializeField] protected Sprite dialogueImage;
    public bool Continuous
    {
        get; protected set;
    }

    public bool Repeat
    {
        get; protected set;
    }
    protected bool displayingCheck = false;
    protected bool endedDialogueLines = false;

    static public event Action<string, Sprite, bool, bool> DisplayDialogueString;

    public virtual void InteractAction(GameObject _interacter)
    {
        if (Continuous)
        {
            if (index + 1 < dialogueLines.Count)
            {
                index++;
                if (DialogueHandler.currentSpeaker != null)
                {
                    if (DialogueHandler.currentSpeaker != gameObject)
                    {
                        index = 0;
                        DialogueHandler.currentSpeaker = gameObject;
                    }
                }
                else
                {
                    DialogueHandler.currentSpeaker = gameObject;
                }
            } else
            {
                endedDialogueLines = true;
                DialogueHandler.currentSpeaker = null;
                index = (Repeat) ? 0 : index;
            }
        } else
        {
            if (index + 1 < dialogueLines.Count)
            {
                if (!displayingCheck)
                {
                    index++;
                    if (DialogueHandler.currentSpeaker != null)
                    {
                        if (DialogueHandler.currentSpeaker != gameObject)
                        {
                            index = 0;
                            DialogueHandler.currentSpeaker = gameObject;
                        }
                    } else
                    {
                        DialogueHandler.currentSpeaker = gameObject;
                    }
                }
            } else
            {
                endedDialogueLines = true;
                DialogueHandler.currentSpeaker = null;
                index = (Repeat) ? 0 : index;
            }

            displayingCheck = !displayingCheck;
        }

        DisplayDialogueString?.Invoke(dialogueLines[index], dialogueImage, Continuous, endedDialogueLines);
        endedDialogueLines = (Repeat) ? false : endedDialogueLines;
    }
}