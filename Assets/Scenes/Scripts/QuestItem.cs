using UnityEngine;

public class QuestItem : MonoBehaviour
{
    public string itemName = "Health Potion"; // This should now be visible in Inspector

    void OnMouseDown()
    {
        // Check if InventoryManager exists
        if (InventoryManager.instance != null)
        {
            // Add to inventory
            InventoryManager.instance.AddItem(itemName);
            Debug.Log("Collected: " + itemName);
        }
        else
        {
            Debug.LogError("InventoryManager not found!");
        }

        // Remove from world
        Destroy(gameObject);
    }
}