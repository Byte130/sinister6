using UnityEngine;
using System.Collections.Generic;
using System;

public class spawn2 : MonoBehaviour
{
    [SerializeField] private List<GameObject> spawnpoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager playerManager = FindObjectOfType<playerManager>();
        playerManager.givePlayers();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void getplayers(List<GameObject> players)
    {
        playerManager playerManager = FindObjectOfType<playerManager>();
        for (int i = 0; i < players.Count; i++)
        {
            if (i < spawnpoints.Count)
            {
                GameObject player = players[i];
                Transform spawnPoint = spawnpoints[i].transform;
                player.transform.position = spawnPoint.position;
                player.transform.rotation = spawnPoint.rotation;
            }
            else
            {
                Debug.LogWarning("Not enough spawn points for all players.");
            }
        }

    }
}
