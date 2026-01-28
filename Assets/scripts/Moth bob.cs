using UnityEngine;

public class Mothbob : MonoBehaviour
{
    public AnimationCurve bob;
    public float time;
    public float progress;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //set up an animation curve for the bobbing movement of the moths 
        time += Time.deltaTime; 
        if(time > 1)
        {
            time = 0;
        }

        progress = bob.Evaluate(time);

        Vector2 move = transform.position;
        move.y += progress; //used this instead of transistion.position = new Vector2.one * progress because I need the animation curve to only affect the y value of the moths 
        transform.position = move;
           
    }
}
