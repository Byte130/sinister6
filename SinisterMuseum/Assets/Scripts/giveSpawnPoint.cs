using UnityEngine;
using System.Collections.Generic;
using System.Xml.Serialization;

public class giveSpawnPoint : MonoBehaviour
{
    public List<GameObject> spawnPoints;

    private void Start()
    {
        playerManager playerManager = FindObjectOfType<playerManager>();
        if (playerManager != null)
        {
            playerManager.GiveSpawnPoints(spawnPoints);
        }
        else
        {
            Debug.LogWarning("playerManager not found in the scene.");
        }
    }
}
