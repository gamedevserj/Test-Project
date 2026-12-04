using UnityEngine;

public class PlayerControllerTopDown : MonoBehaviour
{
    [SerializeField] private float speed = 5;

    // Update is called once per frame
    void Update()
    {
        var velocity = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        transform.Translate(velocity * Time.deltaTime * speed);
    }
}
