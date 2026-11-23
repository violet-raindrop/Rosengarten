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

    public void ReadInput(InputAction aimAction, InputAction pinAction)
    {
        offset = aimAction.ReadValue<Vector2>();
        cursor.SetActive(pinAction.IsPressed() && focusedEnemy != null); 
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
