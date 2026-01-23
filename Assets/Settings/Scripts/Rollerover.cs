using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Rendering.CameraUI;

public class Rollerover : MonoBehaviour
{
    public bool timerIsRunning;
    public float timer = 0;
    public AnimationCurve vibrate;
    public float output; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        float distance = Vector2.Distance(transform.position, mousePos);

        if (distance < 0.5f)
        {
            timerIsRunning = true;
        }
        else
        {
            timerIsRunning = false;   
        }

        if(timerIsRunning)
        {
            timer += Time.deltaTime * 2;
        }
        else
        {
            timer = 0;
        }

      
        output = vibrate.Evaluate(timer);

        transform.position = Vector3.one * output;

        if (timer > 1f)
        {
            timer = 0f;
        }

    }
}
