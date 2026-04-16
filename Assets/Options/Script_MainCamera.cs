using UnityEngine;

public class Script_MainCamera : MonoBehaviour
{
    public Transform player; // Assign the player in the inspector
    public Vector3 offset;  // Variable to be set in the inspector for the distance between the camera and the player

    private void LateUpdate()
    {
        transform.position = player.position + offset; // Everytime the player position updates, the camera position updates too.
    }
}
