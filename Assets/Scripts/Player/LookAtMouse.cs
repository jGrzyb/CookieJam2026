using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class LookAtMouse : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()); 
        Vector2 direction = mousePos - new Vector2(transform.position.x, transform.position.y);
        transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

    }
}
