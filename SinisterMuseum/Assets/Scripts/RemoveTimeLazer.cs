using UnityEngine;

public class RemoveTimeLazer : MonoBehaviour
{
    //the lazer object
    [SerializeField] GameObject Lazer;

    //variables for the timer
    [SerializeField ]float SpawnTimer = 0;
    [SerializeField] float MaxSpawnTime = 20;

    bool TimerIsTrue = true;

    //make sure the lazer isnt active at first
    private void Start()
    {
        Lazer.SetActive(false);
    }

    private void Update()
    {
        //only activate the timer once
        if (TimerIsTrue == true)
        {
            SpawnTimer += Time.deltaTime;
        }
        //once the timer is to its max, activate the lazer
        if (SpawnTimer >= MaxSpawnTime) 
        {
          Lazer.SetActive(true);
          TimerIsTrue = false;
        }
        //make sure the timer is set to zero, so that the lazer doesnt get activated again
        if (TimerIsTrue == false) 
        {
            SpawnTimer = 0;
        }
    }
}