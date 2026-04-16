using System.Collections;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class Script_Cube : MonoBehaviour
{

    private float CubePush_X = 1.5f; // The distance the cube will move
    private float CubePush_V = 1.5f; // The velocity the cube will take
    private Vector3 CubePush_Init;
    private float Cube_Time = 0;
    public GameObject Cube_Push;


    void Start()
    {
        Debug.Log("Script started");
        CubePush_Init = Cube_Push.transform.position;
    }


    // When the player triggers collides the box, triggers the next function
    private void OnTriggerEnter(Collider other)
    {
            StartCoroutine(Move_Cube());
    }
                IEnumerator Move_Cube()
    {
        //The cube moves forward   
        yield return StartCoroutine(Move_Cube_Movement(CubePush_Init, CubePush_Init + Vector3.left * CubePush_X));
        //The cube moves backward
        yield return StartCoroutine(Move_Cube_Movement(CubePush_Init + Vector3.left * CubePush_X, CubePush_Init));
    }

    // Loop to set a timer for the movement of the cube
    IEnumerator Move_Cube_Movement(Vector3 start, Vector3 end)
    {
        Cube_Time = 0; // Reset the time counter
        while (Cube_Time < 1)
        {
            Cube_Time += Time.deltaTime * CubePush_V;
            Cube_Push.transform.position = Vector3.Lerp(start, end, Cube_Time);
            yield return null;
        }
}
        
}










