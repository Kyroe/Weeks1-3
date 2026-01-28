using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MothLIght : MonoBehaviour
{
    public Vector2 startPos;
    //end pos is mousePos; 
    public Camera gameCam;
    public float progress;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = gameCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = 0;

     //   progress += Time.deltaTime;
        transform.position = Vector2.Lerp(startPos, mousePos, progress);

        if (mousePos.x < 0)
        {
            progress += Time.deltaTime;
        }else
        {
            progress -= Time.deltaTime;
        }

        if (progress < 0)
        {
            progress = 0;
        }

        if(progress > 1)
        {
           progress = 1;
            
        }

        //if (mousePos.x > Screen.width/2)
        //{
        //    progress *= sideA;
        //}

    }
}
