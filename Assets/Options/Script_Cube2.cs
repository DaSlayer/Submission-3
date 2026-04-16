using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Script_Cube2 : MonoBehaviour
{

    public GameObject Section_4;
    public GameObject Cube_Trigger2;
    public GameObject Invisible_Wall;
    public GameObject End_Show;
    public Camera Camera1;
    public Camera Camera2;
    private Vector3 CubeDown_Init;
    private float CubeDown_Y = 2f; // The distance the cube will move
    private float CubeDown_V = 1f; // The velocity the cube will take
    private float CubeRot_V = 3f; // The velocity the cube will take
    private float Cube_Time = 0;
    private float duration = 2f;
    private float X = 0;
    private void OnTriggerEnter(Collider other)
    {
        Invisible_Wall.SetActive(false); // Deactivates the invisible wall because it doesn't lets the ball to fall if it's active
        CubeDown_Init = Section_4.transform.position;
        // Call the Function Move_Cube_Movement
        StartCoroutine(Move_Cube_Movement(CubeDown_Init, CubeDown_Init + Vector3.down * CubeDown_Y));

    }

    IEnumerator Move_Cube_Movement(Vector3 start, Vector3 end)
    {
        // A Loop that will move the Cube down while the var Cube_Time is less than 1
        while (Cube_Time < 1)
        {
            // The Time passed between the last frame multiplied by the velocity we have assigned is added to the var Cube_Time
            Cube_Time += Time.deltaTime * CubeDown_V;
            // The Cube is moved to the Start and End previously assigned arguments in the Velocity assigned with Cube_Time var as argument
            Section_4.transform.position = Vector3.Lerp(start, end, Cube_Time);
            // end of the loop
            yield return null;
        }

        // A Loop that will wait 1 second while the var X is less than 1
        while (X < 1)
        {
            Debug.Log("Waiting 1 second");
            // Add 1 to the variable X to stop the loop after this loop
            X = X + 1;
            // We will wait for 1 second
            yield return new WaitForSeconds(1f);
            Debug.Log("1 second passed");
        }
        // Call the Function Move_Cube_Rotation
        StartCoroutine(Move_Cube_Rotation());
    }
        IEnumerator Move_Cube_Rotation()
        {
        
        Cube_Time = 0; // Reset the timer
        Quaternion startRotation = Section_4.transform.rotation; // Set the startRotation var to the starting rotation position
        Quaternion targetRotation = Section_4.transform.rotation * Quaternion.Euler(125f, 0f, 0f); // Set the targetRotation var to the 125 grades down

        
        // A loop to rotate the cube
        while (Cube_Time < duration)
        {
            Cube_Time += Time.deltaTime * CubeRot_V;
            Section_4.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, Cube_Time / duration);
            yield return null;
        }

        Camera1.gameObject.SetActive(false); // Deactivate the main camera
        Camera2.gameObject.SetActive(true); // Activate the Second camera
        End_Show.SetActive(true); // Show the End of the Show
    }
}


