using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class UserInput : MonoBehaviour
{
    InputSystem_Actions inputActions;

    //[Header("-------Variables--------")]

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputActions = new();
        inputActions.Enable();
        inputActions.Player.Enable();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.Tap.WasPressedThisFrame())
        {
            print("touched");
        }
    }
}
