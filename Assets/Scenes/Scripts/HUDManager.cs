using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public Text reputationText;

    void Update()
    {
        // Update reputation display every frame
        string reputationStatus = "Neutral";
        Color reputationColor = Color.white;

        if (ReputationManager.playerReputation >= 10)
        {
            reputationStatus = "Hero";
            reputationColor = Color.green;
        }
        else if (ReputationManager.playerReputation <= -10)
        {
            reputationStatus = "Criminal";
            reputationColor = Color.red;
        }

        reputationText.text = $"Reputation: {ReputationManager.playerReputation} ({reputationStatus})";
        reputationText.color = reputationColor;
    }
}