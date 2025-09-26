using UnityEngine;
using UnityEngine.UI;

public class SimpleNPC : MonoBehaviour
{
    public Text dialogueText; // Now references the world-space text
    private int conversationState = 0;

    void OnMouseDown()
    {
        if (dialogueText != null)
        {
            if (conversationState == 0)
            {
                dialogueText.text = "Buy something?";
                conversationState = 1;
            }
            else if (conversationState == 1)
            {
                dialogueText.text = "Potions here!";
                conversationState = 2;
            }
            else
            {
                dialogueText.text = "Come back!";
                conversationState = 0;
            }
        }
    }
}