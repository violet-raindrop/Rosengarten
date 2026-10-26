using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{
    public Player pov;
    public float easing = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector2(pov.transform.position.x, pov.transform.position.y);
    }

    // Update is called once per frame
    void Update()
    {
        // ease to target (player)
        Vector3 move = pov.transform.position - transform.position;
        move *= easing;
        move *= Time.deltaTime;
        transform.position += move;
    }
}
