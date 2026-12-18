using System.Buffers;
using UnityEngine;
using UnityEngine.InputSystem;

public class PinCursor : MonoBehaviour
{
    // enemy the cursor will appear on 
    public GameObject focusedEnemy;
    // cursor object
    private GameObject cursor;
    // cursor icon to be instantiated
    public GameObject cursorIcon;
    // direction of cursor (right stick)
    private Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cursor = Instantiate(cursorIcon, transform);
    }

    public void ActivateCursor(bool boolVal = true)
    {
        cursor.SetActive(boolVal && focusedEnemy != null);
    }

    public void ReadInput(InputAction aimAction)
    {
        offset = aimAction.ReadValue<Vector2>();
    }

    public Vector2 ReadCursor()
    {
        return offset;
    }

    // visual for cursor
    void Update()
    {
        if (focusedEnemy != null)
        {
            transform.position = focusedEnemy.transform.position;
            cursor.transform.position = transform.position + offset;
        }
    }
}
