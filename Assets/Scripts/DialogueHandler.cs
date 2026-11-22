using UnityEngine;

public class DialogueHandler : MonoBehaviour
{
    static public DialogueHandler instance;

    static private DialogueInteract _currentSpeaker;
    static public DialogueInteract CurrentSpeaker
    {
        get { return _currentSpeaker; }
        set
        {
            DialogueInteract _speaker = value;
            if (_speaker != _currentSpeaker)
            {
                instance.SpeakerChange();
            }
            _currentSpeaker = _speaker;
        }
    }
    private bool dialogueShowing = false;
    private int index = 0;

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
    }

    public void HandleDialogue(DialogueInteract speaker)
    {
        CurrentSpeaker = speaker;

        if (!dialogueShowing)
        {
            dialogueShowing = true;
            index = (CurrentSpeaker.hasFinished && !CurrentSpeaker.Repeat) ? CurrentSpeaker.DialogueLines.Count - 1 : index;
            UIHandler.instance.ShowDialogueBox(CurrentSpeaker.DialogueLines[index], CurrentSpeaker.dialogueImage);
        } else
        {
            if (CurrentSpeaker.Continuous)
            {
                if (index + 1 < CurrentSpeaker.DialogueLines.Count)
                {
                    index++;
                    index = (CurrentSpeaker.hasFinished && !CurrentSpeaker.Repeat) ? CurrentSpeaker.DialogueLines.Count - 1 : index;
                    UIHandler.instance.ShowDialogueBox(CurrentSpeaker.DialogueLines[index], CurrentSpeaker.dialogueImage);
                } else
                {
                    CurrentSpeaker.hasFinished = true;

                    dialogueShowing = false;
                    CurrentSpeaker = null;
                    UIHandler.instance.HideDialogueBox();
                }
            } else
            {
                if (index + 1 < CurrentSpeaker.DialogueLines.Count)
                {
                    index++;
                    index = (CurrentSpeaker.hasFinished && !CurrentSpeaker.Repeat) ? CurrentSpeaker.DialogueLines.Count - 1 : index;
                } else
                {
                    CurrentSpeaker.hasFinished = true;
                    CurrentSpeaker = null;
                }

                dialogueShowing = false;
                UIHandler.instance.HideDialogueBox();
            }
        }
    }

    private void SpeakerChange()
    {
        dialogueShowing = false;
        index = 0;
    }
}
