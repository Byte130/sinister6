using UnityEngine;

public class resetManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager playerManager = FindObjectOfType<playerManager>();
        playerManager.ResetPlayerData();
        playerManager.allowMask();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
