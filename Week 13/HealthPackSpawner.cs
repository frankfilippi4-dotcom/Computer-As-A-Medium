using UnityEngine;

public class HealthPackSpawner : MonoBehaviour
{
    [SerializeField] private GameObject healthPackPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private void Start()
    {
        int index = Random.Range(0, spawnPoints.Length);
        Instantiate(healthPackPrefab, spawnPoints[index].position, Quaternion.identity);
    }
}
