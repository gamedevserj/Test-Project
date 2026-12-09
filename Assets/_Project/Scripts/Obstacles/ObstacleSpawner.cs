using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private Obstacle obstacle;
    [SerializeField] private float range = 2;
    [SerializeField] private float positionX = 5;
    [SerializeField] private float distanceBetweenObstacles = 3;
    [SerializeField] private int poolSize = 10;

    //private Queue<GameObject> pool = new();

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var positionY = Random.Range(-2f, 2f);
            var spawnPosition = new Vector3(positionX + (distanceBetweenObstacles * i), positionY, 0);
            var obstacleObj = Instantiate(obstacle, spawnPosition, Quaternion.identity);
            obstacleObj.SetSpawner(this);

            //obstacleObj.SetActive(false);
            //pool.Enqueue(obstacleObj);
        }
        //StartCoroutine(nameof(SpawnObstacle));
    }

    public void ReturnToPool(Obstacle obs)
    {
        var positionY = Random.Range(-2f, 2f);
        var spawnPosition = new Vector3(positionX, positionY, 0);
        obs.transform.position = spawnPosition;
    }

    private IEnumerator SpawnObstacle()
    {
        yield return new WaitForSeconds(1);
        var positionY = Random.Range(-2f, 2f);
        var spawnPosition = new Vector3(positionX, positionY, 0);

        Instantiate(obstacle, spawnPosition, Quaternion.identity);
        StartCoroutine(nameof(SpawnObstacle));
    }
}
