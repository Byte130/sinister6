using UnityEngine;

public class RemoveTimeLazer : MonoBehaviour
{

    [SerializeField] GameObject Lazer;

    [SerializeField ]float SpawnTimer = 0;
    [SerializeField] float MaxSpawnTime = 20;

    bool TimerIsTrue = true;

    private void Start()
    {
        Lazer.SetActive(false);
    }

    private void Update()
    {
        if (TimerIsTrue == true)
        {
            SpawnTimer += Time.deltaTime;
        }
        if (SpawnTimer >= MaxSpawnTime) 
        {
          Lazer.SetActive(true);
          TimerIsTrue = false;
        }
        if (TimerIsTrue == false) 
        {
            SpawnTimer = 0;
        }
    }
}