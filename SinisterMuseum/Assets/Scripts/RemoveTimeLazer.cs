using UnityEngine;

public class RemoveTimeLazer : MonoBehaviour
{

    [SerializeField] GameObject Lazer;

    float SpawnTimer = 0;
    [SerializeField] float MaxSpawnTime = 20;

    private void Start()
    {
        Lazer.SetActive(false);
    }

    private void Update()
    {
        SpawnTimer += Time.deltaTime;
        if (SpawnTimer >= MaxSpawnTime) 
        {
          Lazer.SetActive(true);
        }
    }
}