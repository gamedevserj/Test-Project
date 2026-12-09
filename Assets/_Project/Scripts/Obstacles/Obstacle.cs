using TMPro;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private float speed = 3;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private float minXPosition = -10;

    private Transform tr;
    private ObstacleSpawner obstacleSpawner;

    private void Awake()
    {
        tr = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        tr.Translate(Vector3.left * Time.deltaTime * speed, Space.World);
        if (tr.position.x < minXPosition)
        {
            obstacleSpawner.ReturnToPool(this);
        }
    }

    public void SetSpawner(ObstacleSpawner spawner)
    {
        obstacleSpawner = spawner;
    }
}
