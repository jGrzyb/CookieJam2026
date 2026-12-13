using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class LookAtMouse : MonoBehaviour
{
    public static LookAtMouse instance;
    public Camera camera;

    private void Start()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if(PlayerMovement.instance.isDodging)
        {
            return;
        }
        Vector2 mousePos = camera.ScreenToWorldPoint(Mouse.current.position.ReadValue()); 
        Vector2 direction = mousePos - new Vector2(transform.position.x, transform.position.y);
        transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

    }
}
