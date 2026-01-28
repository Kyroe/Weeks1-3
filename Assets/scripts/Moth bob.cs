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
        time += Time.deltaTime; 
        if(time > 1)
        {
            time = 0;
        }

        progress = bob.Evaluate(time);

        Vector2 move = transform.position;
        move.y += progress; 
        transform.position = move;
           
    }
}
