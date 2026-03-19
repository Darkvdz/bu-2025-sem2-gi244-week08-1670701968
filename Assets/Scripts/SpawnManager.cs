using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    
    public GameObject[] obstaclePrefab;
    private int randomObstacleIndex;
    
    public float spawnRate = 2f;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0, spawnRate);
    }

    void Spawn()
    {
        // 1.18 stop moving left when the game is over
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        if (isGameOver)
        {
            return;
        }
        
        randomObstacleIndex = Random.Range(0, obstaclePrefab.Length);

        Instantiate(
            obstaclePrefab[randomObstacleIndex],
            spawnPoint.position,
            obstaclePrefab[randomObstacleIndex].transform.rotation
        );
    }
}
