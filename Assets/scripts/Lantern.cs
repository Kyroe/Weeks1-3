using UnityEngine;
using UnityEngine.InputSystem;

public class Lantern : MonoBehaviour
{
    public Camera gameCam; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    // track the lantern to the mouse position 
        Vector3 currMousePos = gameCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        currMousePos.z = 0;
        transform.position = currMousePos;
    }
}
