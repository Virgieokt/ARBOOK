using UnityEngine;

public class RotateObject : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            Vector2 touchDeltaPosition = Input.GetTouch(0).deltaPosition;
            transform.Rotate(Vector3.up, -touchDeltaPosition.x * speed * Time.deltaTime);
        }
    }
}