using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float minY = -1f;
    public float maxY = 2f;
    public float delay = 1.8f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnPipe), 1f, delay);
    }

    void SpawnPipe()
    {
        float y = Random.Range(minY, maxY);
        Instantiate(pipePrefab, new Vector3(transform.position.x, y, 0), Quaternion.identity);
    }
}