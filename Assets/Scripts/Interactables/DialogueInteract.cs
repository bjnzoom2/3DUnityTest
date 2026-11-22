using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class DialogueInteract : MonoBehaviour, IInteractable
{
    public bool Toggle => false;
    public virtual string InteractText { get; set; } = "E to Talk";
    public List<string> DialogueLines 
    {
        get; protected set;
    }
    [SerializeField] public Sprite dialogueImage;
    public bool Continuous
    {
        get; protected set;
    }
    public bool Repeat
    {
        get; protected set;
    }
    [NonSerialized] public bool hasFinished = false;

    public virtual void InteractAction(GameObject _interacter)
    {
        DialogueHandler.instance.HandleDialogue(this);
    }
}