using UnityEngine;

public class DialogueHandler : MonoBehaviour
{
    static public DialogueHandler instance;

    static public GameObject currentSpeaker = null;

    private void Update()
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
}
