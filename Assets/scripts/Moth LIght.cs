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
        //track the mouse position and use it as the end pos of the moths 
        Vector3 mousePos = gameCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = 0;
        transform.position = Vector2.Lerp(startPos, mousePos, progress);

        //if mouse position is on the left side of the screen, increase the progress and move the moths towards the end position
        if (mousePos.x < 0)
        {
            progress += Time.deltaTime;
        }else //if mouse position is on the right side of the screen, decrease the progress so the moths move back to their original start positions. 
        {
            progress -= Time.deltaTime;
        }
        // progress value must stay in the range of 0 and 1 so theres no delays when the mouse position enters the correct side -> moths can start moving towards end pos right away
        if (progress < 0)
        {
            progress = 0;
        }

        if(progress > 1)
        {
           progress = 1;
            
        }

    }
}
