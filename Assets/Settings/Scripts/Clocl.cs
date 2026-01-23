using UnityEngine;

public class Clocl : MonoBehaviour
{
    public float timeSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 clockTurn = transform.eulerAngles;
        clockTurn.z -= timeSpeed * Time.deltaTime;
        transform.eulerAngles = clockTurn;
    }
}
