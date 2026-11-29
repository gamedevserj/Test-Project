using UnityEngine;

public class ControllerExample : MonoBehaviour, IPlayerController
{
    public void Jump()
    {
        Debug.Log("pressed jump");
    }
}
