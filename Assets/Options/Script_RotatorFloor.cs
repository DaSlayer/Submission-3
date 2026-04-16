using UnityEngine;

public class Script_RotatorFloor : MonoBehaviour
{
    public float speed = 50f; // Speed of the Rotator Floor

    void Update()
    {
        transform.Rotate ( Vector3.up * speed * Time.deltaTime, Space.Self ); // Rotate the Floor
    }
}
