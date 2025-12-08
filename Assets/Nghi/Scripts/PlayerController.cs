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
    //Tại sao phải có biến này: Biến này giúp lưu trữ vận tốc hiện tại
    //của người chơi để có thể áp dụng gia tốc và giảm tốc một cách mượt mà khi di chuyển.

    //Tại sao phải store currentVelocity trên đây thay vì tạo biến bên dưới hàm HandleMovement?
    // Vì biến này cần được duy trì giữa các khung hình (frames) để tính toán vận tốc hiện tại
    // của người chơi dựa trên đầu vào và thời gian. Nếu tạo biến bên trong hàm,
    // nó sẽ bị khởi tạo lại mỗi khi hàm được gọi, làm mất đi thông tin về vận tốc hiện tại.
    // Việc lưu trữ biến này ở cấp độ lớp (class level) cho phép chúng ta giữ nguyên giá trị
    // của nó giữa các lần gọi hàm, giúp việc áp dụng gia tốc và giảm tốc trở nên chính xác và mượt mà hơn.

    // Start is called before the first frame update
    private void Awake()
    {
        //Auto tìm kiếm component CharacterController trên cùng một GameObject Player
        //Khỏi cần phải gán kéo thả thủ công trong Inspector
        characterController = GetComponent<CharacterController>();
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         HandleMovement();
    }

    private void HandleMovement()
    {
        // Lấy đầu vào từ người chơi
        // Tại sao phải dùng GetAxisRaw thay vì GetAxis?
        // Vì GetAxisRaw trả về giá trị thẳng (0, 1, -1) mà không có sự làm mượt,
        // giúp phản hồi nhanh hơn cho các hành động di chuyển tức thì.
        // Điều này đặc biệt hữu ích trong các trò chơi yêu cầu phản ứng nhanh và chính xác.

        // ------------------------INPUT PC------------------------
        //Phần smooth cứ để Lerp lo, không cần phải dùng GetAxis vì nó sẽ làm chậm phản hồi
        float pcX = Input.GetAxisRaw("Horizontal");
        float pcZ = Input.GetAxisRaw("Vertical");
        Vector2 pcInput = new Vector2(pcX, pcZ);

        // Tại sao đầu vào lại gán là zero nếu joystick null? 
        // Vì nếu joystick không được gán (null), ta không có đầu vào từ joystick,
        // nên ta đặt đầu vào mặc định là zero để tránh lỗi và đảm bảo rằng
        // nhân vật không di chuyển khi không có đầu vào từ joystick.

        //Vector2 mobileInput = Vector2.zero; //Nếu không có joystick thì đầu vào là zero
        //if (joystick != null) // Nếu có joystick thì lấy đầu vào từ joystick
        //{
        //    mobileInput = new Vector2(joystick.Horizontal, joystick.Vertical);
        //}

        // ------------------------INPUT MOBILE------------------------
        // Nếu có joystick thì Vector2 mobileInput lấy đầu vào từ joystick, 
        // nếu không có thì Vector2 mobileInput = Vector2.zero
        Vector2 mobileInput = joystick != null ?
            new Vector2(joystick.Horizontal, joystick.Vertical) :
            Vector2.zero;

        // Kết hợp đầu vào từ PC và Mobile
        // Tại sao phải cộng hai đầu vào này?
        // Vì người chơi có thể sử dụng cả bàn phím và joystick cùng lúc,
        // việc cộng hai đầu vào giúp tổng hợp tất cả các tín hiệu di chuyển
        // từ cả hai thiết bị, tạo ra trải nghiệm điều khiển linh hoạt và mượt mà hơn.
        // Tại sao currentInput lại là Vector2? 
        // Vì đầu vào di chuyển chỉ cần hai chiều: ngang (x) và dọc (z),
        // trong khi chiều cao (y) không cần thiết cho việc di chuyển trên mặt phẳng.
        // Do đó, sử dụng Vector2 là đủ để biểu diễn hướng di chuyển trong không gian 2D.
        //Vector2 currentInput = pcInput + mobileInput;

        //Vector2 currentInput;
        // Chuẩn hóa để giữ hướng di chuyển, không bị ảnh hưởng bởi độ lớn vector

        //if (pcInput.sqrMagnitude > mobileInput.sqrMagnitude)
        // Tại sao phải dùng sqrMagnitude thay vì magnitude? 
        // Vì sqrMagnitude trả về bình phương độ lớn của vector mà không cần phải tính
        // căn bậc hai, giúp tiết kiệm tài nguyên và tăng hiệu suất khi so sánh độ lớn.

        // Tại sao phải so sánh độ lớn của hai vector đầu vào? 
        // Vì người chơi có thể sử dụng cả hai thiết bị cùng lúc,
        // việc so sánh độ lớn giúp xác định thiết bị nào đang cung cấp đầu vào mạnh hơn,
        // từ đó ưu tiên sử dụng đầu vào từ thiết bị đó để đảm bảo trải nghiệm điều khiển
        // chính xác và mượt mà hơn.
        //{
        //    currentInput = pcInput.normalized; // PC ưu tiên hơn Mobile, PC điều khiển
        //}
        //else
        //{
        //    currentInput = mobileInput.normalized; // Mobile ưu tiên hơn PC, Joystick điều khiển
        //}

        // -----------------------CAMERA----------------------
        // Không đảo input khi thay đổi rotation của camera
        // Giữ nguyên hướng di chuyển dựa trên input ban đầu
        Vector2 currentInput = 
            pcInput.sqrMagnitude > mobileInput.sqrMagnitude ?
            pcInput : mobileInput;

        // Không làm movement world-space nữa
        // Movement theo camera mới đúng
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        // Như con người, nhân vật khi di chuyển sẽ phải cần có hướng
        // để biết di chuyển tới đâu
        // Hướng di chuyển là một vector 3 chiều (trong không gian 3D) 
        // Tạo vector hướng di chuyển phải dựa trên đầu vào của người chơi 
        // Vector 3 cần 3 tham số x,y,z, trong đó y là chiều cao nên ta để 0
        // x là ngang trái phải, z là dọc trước sau

        Vector3 direction =
            (camRight * currentInput.x + camForward * currentInput.y).normalized;

        // Không normalized direction thì khi đi chéo sẽ nhanh hơn đi thẳng 
        // do vector chéo có độ lớn lớn hơn vector thẳng (như định lý Pytago)

        // Theo trục thế giới, nên input sẽ bị đảo khi camera xoay, không dùng
        //Vector3 direction = new Vector3(currentInput.x, 0, currentInput.y);

        // Như con người, nhân vật khi di chuyển có hướng cũng sẽ phải có tốc độ
        // để biết di chuyển nhanh hay chậm
        // Vector Hướng di chuyển * Tốc độ = Vector Vận tốc mong muốn
        Vector3 targetVelocity = direction * speed;

        // Áp dụng gia tốc và giảm tốc để tính vận tốc hiện tại, làm mượt chuyển động Lerp
        //direction.magnitude trả về độ lớn của vector direction (độ dài của vector)
        float accelRate = direction.sqrMagnitude > 0 ? acceleration : deceleration;

        currentVelocity = Vector3.Lerp(
            currentVelocity, targetVelocity, accelRate * Time.deltaTime);
        //Lerp giữa vận tốc hiện tại và vận tốc mục tiêu (hoặc zero nếu không có đầu vào)
        //Nếu có đầu vào di chuyển, sử dụng gia tốc, nếu không có thì dùng giảm tốc
        // Nhân thời gian deltaTime để đảm bảo tính nhất quán theo thời gian

        // Di chuyển nhân vật dựa trên vận tốc hiện tại và thời gian giữa các khung hình
        characterController.Move(currentVelocity * Time.deltaTime);

        //Nếu độ dài Vector direction > 0 (có đầu vào di chuyển) 
        // thì quay nhân vật theo hướng di chuyển

        //if (direction.magnitude > 0)
        //{
        //    // Nếu có đầu vào di chuyển, áp dụng gia tốc
        //    currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.deltaTime);
        //}
        //else
        //{
        //    // Nếu không có đầu vào di chuyển, áp dụng giảm tốc
        //    currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, deceleration * Time.deltaTime);
        //}

        // ----------------------ROTATION----------------------
        // Quay nhân vật theo hướng di chuyển
        if (direction.magnitude > 0.001f) // Chỉ quay khi có đầu vào di chuyển
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            // Cái rotation của Player sẽ là kết quả của Slerp giữa
            // rotation hiện tại và rotation mới, nhìn theo hướng di chuyển direction
            // Nhân với rotationSpeed và deltaTime để điều chỉnh tốc độ quay
            transform.rotation = Quaternion.Slerp( 
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // ----------------------ANIMATION----------------------
        // Tỷ lệ tốc độ hiện tại so với tốc độ tối đa
        // Tính cái này để làm gì? 
        // Để truyền vào Animation Controller, giúp điều chỉnh tốc độ chạy của nhân vật
        // Lấy độ lớn của vector vận tốc hiện tại chia cho tốc độ tối đa 
        // để có tỷ lệ phần trăm tốc độ (0 đến 1) 
        // Dùng cái này để set parameter Speed trong Animator
        float speedPercent = currentVelocity.magnitude / speed;
        playerAnimation.SetMoveSpeed(speedPercent);

    }
}
