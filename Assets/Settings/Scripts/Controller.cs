using NUnit.Framework;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Controller : MonoBehaviour
{

    public float moveSpeed;
    public float rotaSpeed;

    public SpriteRenderer SpriteRenderer;
    public Color startingColor;

    public List<SpriteRenderer> controlableRenders;
    public List<Transform> controlledTrans;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpriteRenderer.color = startingColor; //reset alphas cause unity is weird

        controlledTrans.Add(transform);

    }

    // Update is called once per frame
    void Update()
    {

        Vector3 currentMousePos = Mouse.current.position.ReadValue(); 
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(currentMousePos); 
        worldMousePos.z = 0;

        //bound only applies to one, but were checking a list so we use a for loop to iterate the process over all the list elements 
        bool leftisPressed = Mouse.current.leftButton.wasPressedThisFrame;
        if (leftisPressed)
        {

            
            for(int i = 0; i < controlableRenders.Count; i++)
            {
                SpriteRenderer currnentSpriteRenderer = controlableRenders[i];
                bool isHover = currnentSpriteRenderer.bounds.Contains(worldMousePos);
                if (isHover)
                {
                    controlledTrans.Add(currnentSpriteRenderer.transform);
                }
            }
        //    Debug.Log("left is held");
        
        }

        for(int i = 0; i < controlledTrans.Count; i++)
        {
            Transform currentTrans = controlledTrans[i];
            bool leftArrowHeld = Keyboard.current.leftArrowKey.isPressed;
            bool rightArrowHeld = Keyboard.current.rightArrowKey.isPressed;
            bool upArrowHeld = Keyboard.current.upArrowKey.isPressed;
            bool downArrowHeld = Keyboard.current.downArrowKey.isPressed;
            if (leftArrowHeld)
            {
                currentTrans.eulerAngles += transform.forward * rotaSpeed * Time.deltaTime;
            }
            if (rightArrowHeld)
            {
                currentTrans.eulerAngles -= transform.forward * rotaSpeed * Time.deltaTime;
            }
            if (upArrowHeld)
            {
                currentTrans.position += transform.up * moveSpeed * Time.deltaTime;
            }
            if (downArrowHeld)
            {
                currentTrans.position -= transform.up * moveSpeed * Time.deltaTime;
            }
        }


        //bool leftisPressed = Mouse.current.leftButton.wasPressedThisFrame;
        //if (leftisPressed)
        //{
        //    Debug.Log("left is Pressed");
        //}
        //bool leftisReleased = Mouse.current.leftButton.wasReleasedThisFrame;
        //if (leftisReleased)
        //{
        //    Debug.Log("left is released");
        //}

        //bool spaceIsPressed = Keyboard.current.spaceKey.isPressed;

        //bool upIsPressed = Keyboard.current.upArrowKey.isPressed;
        //Vector3 upY = transform.position;
        //if (upIsPressed)
        //{
        //    upY.y += moveSpeed * Time.deltaTime;

        //}
        //transform.position = upY;

        //bool downIsPressed = Keyboard.current.downArrowKey.isPressed;
        //Vector3 downY = transform.position;
        //if (downIsPressed)
        //{
        //    downY.y -= moveSpeed * Time.deltaTime;

        //}
        //transform.position = downY;

        //bool rightIsPressed = Keyboard.current.rightArrowKey.isPressed;
        //Vector3 rightZ = transform.eulerAngles;
        //if (rightIsPressed)
        //{
        //    rightZ.z -= rotaSpeed * Time.deltaTime;

        //}
        //transform.eulerAngles = rightZ;

        //bool leftIsPressed = Keyboard.current.leftArrowKey.isPressed;
        //Vector3 leftZ = transform.eulerAngles;
        //if (leftIsPressed)
        //{
        //    leftZ.z += rotaSpeed * Time.deltaTime;

        //}
        //transform.eulerAngles = leftZ;

        //simple way of doing

        //bool leftArrowHeld = Keyboard.current.leftArrowKey.isPressed;
        //bool rightArrowHeld = Keyboard.current.rightArrowKey.isPressed;
        //bool upArrowHeld = Keyboard.current.upArrowKey.isPressed;
        //bool downArrowHeld = Keyboard.current.downArrowKey.isPressed;
        //if (leftArrowHeld)
        //{
        //    transform.eulerAngles += transform.forward * rotaSpeed * Time.deltaTime;
        //}
        //if (rightArrowHeld)
        //{
        //    transform.eulerAngles -= transform.forward * rotaSpeed * Time.deltaTime;
        //}
        //if (upArrowHeld)
        //{
        //    transform.position += transform.up * moveSpeed * Time.deltaTime;
        //}
        //if (downArrowHeld)
        //{
        //    transform.position -= transform.up * moveSpeed * Time.deltaTime;
        //}


    }
}
