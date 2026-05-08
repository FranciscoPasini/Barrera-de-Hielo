using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject paperPrefab; // Drag your Paper Prefab here
    public float minSpawnTime = 1f;
    public float maxSpawnTime = 3f;

    private float timer;

    void Start()
    {
        // Set the initial random timer when the game starts
        SetRandomTimer();
    }

    void Update()
    {
        // Decrease the timer by the time passed since the last frame
        timer -= Time.deltaTime;

        // If the timer reaches 0 or below, spawn a paper and reset the timer
        if (timer <= 0f)
        {
            SpawnPaper();
            SetRandomTimer();
        }
    }

    void SetRandomTimer()
    {
        // Pick a random number between min and max
        timer = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void SpawnPaper()
    {
        // Instantiate creates a copy of the prefab at the spawner's exact position
        Instantiate(paperPrefab, transform.position, Quaternion.identity);
    }
}