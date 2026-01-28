using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Stars : MonoBehaviour
{
    public Vector2 startPos;
    public Vector2 endPos;
    public float progress = 0;
    public float startTime;
    public float delay;
    public float timer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // use lerp to move the stars across the screen 
        timer += Time.deltaTime; 

        if (timer > startTime) // stars may start shooting across the screen once a certain value is reached 
        {

            progress += Time.deltaTime * 2f;
            transform.position = Vector2.Lerp(startPos, endPos, progress);

            if (progress > delay) // once the progress hits a certain value, then it is reset to the start position. Used to create more spontaneous movement and variety between stars 
            {
                progress = -0.5f; // resets to a little before start position to add extra variety
            }
        }
        
    }
}
