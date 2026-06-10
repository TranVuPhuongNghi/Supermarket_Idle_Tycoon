using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerAnimation playerAnimation;

    [SerializeField] private float speed = 10f;
    [SerializeField] private float acceleration = 5f;   
    [SerializeField] private float deceleration = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [SerializeField] private Joystick joystick; // Tham chiếu đến đối tượng Joystick

    private CharacterController characterController;
    private Vector3 currentVelocity; // Vận tốc hiện tại của người chơi

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    // Update is called once per frame
    void Update()
    {
         HandleMovement();
    }

    private void HandleMovement()
    {
        //Phần smooth cứ để Lerp lo, không cần phải dùng GetAxis vì nó sẽ làm chậm phản hồi
        float pcX = Input.GetAxisRaw("Horizontal");
        float pcZ = Input.GetAxisRaw("Vertical");
        Vector2 pcInput = new Vector2(pcX, pcZ);

        Vector2 mobileInput = joystick != null ?
            new Vector2(joystick.Horizontal, joystick.Vertical) :
            Vector2.zero;

        // Không đảo input khi thay đổi rotation của camera
        // Giữ nguyên hướng di chuyển dựa trên input ban đầu
        Vector2 currentInput = 
            pcInput.sqrMagnitude > mobileInput.sqrMagnitude ?
            pcInput : mobileInput;

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 direction =
            (camRight * currentInput.x + camForward * currentInput.y).normalized;

        Vector3 targetVelocity = direction * speed;

        float accelRate = direction.sqrMagnitude > 0 ? acceleration : deceleration;

        currentVelocity = Vector3.Lerp(
            currentVelocity, targetVelocity, accelRate * Time.deltaTime);

        characterController.Move(currentVelocity * Time.deltaTime);

        if (direction.magnitude > 0.001f) // Chỉ quay khi có đầu vào di chuyển
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp( 
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        float speedPercent = currentVelocity.magnitude / speed;
        playerAnimation.SetMoveSpeed(speedPercent);
    }
}
