using UnityEngine;
using UnityEngine.UI;

public class QuestItem : MonoBehaviour
{
    public Text dialogueText;

    void OnMouseDown()
    {
        if (dialogueText != null)
        {
            dialogueText.text = "You found a Health Potion!";
            Destroy(gameObject); // Makes the item disappear
        }
    }
}