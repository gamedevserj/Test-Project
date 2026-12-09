using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float lifetime = 3;
    [SerializeField] private float speed = 3;

    private float deactivationTime;
    private Queue<Bullet> pool;

    void Update()
    {
        transform.Translate(Vector3.right * Time.deltaTime * speed, Space.Self);

        if (Time.time > deactivationTime)
        {
            Deactivate();
        }
    }

    public void Initialize(Queue<Bullet> bulletsPool)
    {
        pool = bulletsPool;
    }

    public void Activate()
    {
        deactivationTime = Time.time + lifetime;
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
        pool.Enqueue(this);
    }
}
