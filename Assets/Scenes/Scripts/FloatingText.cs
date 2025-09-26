using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public Transform targetNPC;  // Drag your NPC_Merchant here
    public Vector3 offset = new Vector3(0, 1.5f, 0);  // Height above NPC

    void Update()
    {
        if (targetNPC != null)
        {
            // Make the canvas follow the NPC
            transform.position = targetNPC.position + offset;
        }
    }
}