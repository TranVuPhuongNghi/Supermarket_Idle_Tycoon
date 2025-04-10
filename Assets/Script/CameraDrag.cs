using UnityEngine;

public class CameraDrag : MonoBehaviour
{
    Vector2 lastTouchPosition;
    bool isDragging = false;
    float dragSpeed = 0.0001f;

    void Update()
    {
        // Khi bắt đầu chạm (hoặc click chuột)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if(touch.phase == TouchPhase.Began)
            {
                isDragging = true;
                lastTouchPosition = touch.position;
            }
            else if(touch.phase == TouchPhase.Moved)
            {
                Vector2 delta = touch.position - lastTouchPosition;
                lastTouchPosition = touch.position;

                transform.position -= new Vector3(delta.x * dragSpeed, 0, delta.y * dragSpeed);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isDragging = false;
            }
        }
    }
}
