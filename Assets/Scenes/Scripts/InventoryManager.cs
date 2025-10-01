using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    // Inventory slots
    public Text[] slotTexts = new Text[3];
    private string[] inventoryItems = new string[3] { "Empty", "Empty", "Empty" };

    void Awake()
    {
        instance = this;
    }

    public void AddItem(string itemName)
    {
        for (int i = 0; i < inventoryItems.Length; i++)
        {
            if (inventoryItems[i] == "Empty")
            {
                inventoryItems[i] = itemName;
                UpdateInventoryDisplay();
                return;
            }
        }
        Debug.Log("Inventory is full!");
    }

    void UpdateInventoryDisplay()
    {
        for (int i = 0; i < slotTexts.Length; i++)
        {
            slotTexts[i].text = inventoryItems[i];
        }
    }

    // Method to check if player has an item
    public bool HasItem(string itemName)
    {
        foreach (string item in inventoryItems)
        {
            if (item == itemName) return true;
        }
        return false;
    }
    public GameObject inventoryPanel; // Drag your InventoryPanel here

    void Update()
    {
        // Press I to toggle inventory
        if (Input.GetKeyDown(KeyCode.I))
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }
}