using UnityEngine;
using System.Collections.Generic;

public class VerityTalk : DialogueInteract
{
    private void Start()
    {
        Continuous = true;
        Repeat = true;

        dialogueLines = new List<string>
        {
            "Hey, it's me, It's verity",
            "Ask me anything",
            "I know about a million things",
            "I'll do everything"
        };
    }
}