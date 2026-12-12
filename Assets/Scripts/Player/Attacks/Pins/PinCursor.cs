using System.Buffers;
using UnityEngine;
using UnityEngine.InputSystem;

public class PinCursor : MonoBehaviour
{
    public GameObject focusedEnemy;
    private GameObject cursor;
    public GameObject cursorIcon;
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

    void Update()
    {
        if (focusedEnemy != null)
        {
            transform.position = focusedEnemy.transform.position;
            cursor.transform.position = transform.position + offset;
        }
    }
}
