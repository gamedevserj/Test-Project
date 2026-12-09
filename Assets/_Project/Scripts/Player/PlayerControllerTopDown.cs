using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerTopDown : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    [SerializeField] private Transform rotatingPart;
    [SerializeField] private Bullet bullet;
    [SerializeField] private int pooSize = 30;

    private Queue<Bullet> pool = new();

    private void Start()
    {
        for (int i = 0; i < pooSize; i++)
        {
            var bulletInstance = Instantiate(bullet);
            bulletInstance.Initialize(pool);
            bulletInstance.Deactivate();
            pool.Enqueue(bulletInstance);
        }
    }

    // Update is called once per frame
    void Update()
    {
        var velocity = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        transform.Translate(velocity * Time.deltaTime * speed);

        //Debug.Log(Input.mousePosition);
        var mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        var lookDirection = mousePosition - transform.position;
        FaceDirection(lookDirection);

        if (Input.GetMouseButtonDown(0))
        {
            ActivateBullet();
        }
    }

    private void ActivateBullet()
    {
        var bullet = pool.Dequeue();
        bullet.transform.SetPositionAndRotation(transform.position, rotatingPart.rotation);
        bullet.Activate();
    }

    private void FaceDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rotatingPart.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
