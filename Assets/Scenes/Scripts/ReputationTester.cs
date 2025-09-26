using UnityEngine;

public class ReputationTester : MonoBehaviour
{
    void Update()
    {
        // Press 'G' to gain good reputation
        if (Input.GetKeyDown(KeyCode.G))
        {
            ReputationManager.playerReputation += 5;
            Debug.Log("Good rep! Current: " + ReputationManager.playerReputation);
        }

        // Press 'B' to gain bad reputation  
        if (Input.GetKeyDown(KeyCode.B))
        {
            ReputationManager.playerReputation -= 5;
            Debug.Log("Bad rep! Current: " + ReputationManager.playerReputation);
        }
    }
}