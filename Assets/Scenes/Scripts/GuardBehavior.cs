using UnityEngine;
using UnityEngine.UI;

public class GuardBehavior : MonoBehaviour
{
    public Text dialogueText;

    void OnMouseDown()
    {
        if (dialogueText != null)
        {
            if (ReputationManager.playerReputation >= 0)
            {
                dialogueText.text = "Guard: 'Move along, citizen.'";
            }
            else
            {
                dialogueText.text = "Guard: 'I've got my eye on you, criminal!'";
            }
        }
    }
}