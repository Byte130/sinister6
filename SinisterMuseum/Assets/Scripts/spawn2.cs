using UnityEngine;
using System.Collections.Generic;

public class spawn2 : MonoBehaviour
{
    [SerializeField] private List<GameObject> spawnpoints;
    void Start()
    {
        playerManager playerManager = FindObjectOfType<playerManager>();
        playerManager.GiveSpawnPoints(spawnpoints);
        playerManager.givePlayers();
        playerManager.dontAllowMask();
        
        // Teleport players to spawn locations
        for (int i = 0; i < spawnpoints.Count; i++)
        {
            Debug.Log($"Teleporting player {i} to spawn point {spawnpoints[i].name}");
            if (i < playerManager.players.Count)
            {
                playerManager.players[i].transform.position = spawnpoints[i].transform.position;
                //playerManager.players[i].transform.rotation = spawnpoints[i].transform.rotation;
                Debug.Log($"Player {i} teleported to {spawnpoints[i].name}");   
                // Turn off hasGem or call reset method
                playerManager.players[i].GetComponent<PlayerMovement>()?.ResetPlayer(); 
            }
        }
    }

    void Update()
    {
        
    }

    public void getplayers(List<GameObject> players)
    {
        for (int i = 0; i < players.Count; i++)
        {
            GameObject playerObject = players[i];
            
            if (i < spawnpoints.Count && playerObject != null)
            {
                Transform spawnPoint = spawnpoints[i].transform;
                var rb = playerObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.position = spawnPoint.position;
                    rb.rotation = spawnPoint.rotation;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
                else
                {
                    playerObject.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
                }
                FollowTargets follow = FindFirstObjectByType<FollowTargets>();
                follow.getPlayerTarget(playerObject.transform);
            }
            else if (i >= spawnpoints.Count)
            {
                Debug.LogWarning($"Not enough spawn points for player {i}.");
            }
            else
            {
                Debug.LogWarning($"Player {i} reference is missing.");
            }
        }
    }
}
