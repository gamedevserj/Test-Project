using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    //[SerializeField] private PlayerController controller;

    private IPlayerController iController;

    private void Awake()
    {
        iController = GetComponent<IPlayerController>();
    }

    void Update()
    {
        //var horizontalInput = Input.GetAxis("Horizontal");
        //var verticalInput = Input.GetAxis("Vertical");
        //controller.Move(new Vector2(horizontalInput, verticalInput));

        if (Input.GetKeyDown(KeyCode.Space))
        {
            iController.Jump();
        }
    }
}
