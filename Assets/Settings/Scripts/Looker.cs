using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

public class Looker : MonoBehaviour
{
    public float zMax = 5f;
    public float zMin = 5f;

    public Camera gameCam;

    public float rotationSpeed = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        // ROTATING IN A DIRECTION AND SWAPPING

        // Vector3 currentRota = transform.eulerAngles;
        // currentRota.z += rotationSpeed * Time.deltaTime;

        // transform.eulerAngles = currentRota;

        //if (transform.eulerAngles.z > zMax)
        //{
        //     rotationSpeed *= -1;

        // }

        // if (transform.eulerAngles.z < zMin)
        // {
        //     rotationSpeed *= -1;

        // }

        // Debug.Log(transform.eulerAngles); //like the print syntax from processing 

        Vector3 currentMousePos = Mouse.current.position.ReadValue(); // track mouse
        Vector3 worldMousePos = gameCam.ScreenToWorldPoint(currentMousePos); // covnert screen to world using the game camera
        worldMousePos.z = 0; // reset z value to 0 since the game camera is set 10 units back

        transform.up = worldMousePos - transform.position; // direction = end - start (look at mouse therefore mouse is the end point)

        //.up (green axis -> Y), .right (red axis -> X), .forward (blue axis -> Z)


    }
}
