using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CharacterController controller;   // مكون التحكم في الشخصية
    public Transform cameraTransform;         // مرجع الكاميرا
    public float speed = 5f;                  // سرعة الحركة
    public float gravity = -9.81f;            // قوة الجاذبية
    public float jumpHeight = 1.5f;            // ارتفاع القفز

    private Vector3 velocity;                 // لتخزين حركة الجاذبية
    private bool isGrounded;                  // التحقق من إذا كان اللاعب على الأرض

    void Update()
    {
        // التحقق مما إذا كان اللاعب على الأرض
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // تثبيت اللاعب على الأرض
        }

        // قراءة مدخلات لوحة المفاتيح
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // حساب اتجاه الحركة بناءً على اتجاه الكاميرا
        Vector3 moveDirection = (cameraTransform.forward * vertical + cameraTransform.right * horizontal).normalized;

        // تجاهل المحور العمودي (Y)
        moveDirection.y = 0;

        // تحريك اللاعب
        controller.Move(moveDirection * speed * Time.deltaTime);

        // القفز
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // تطبيق الجاذبية
        velocity.y += gravity * Time.deltaTime;

        // تحريك اللاعب على المحور العمودي
        controller.Move(velocity * Time.deltaTime);
    }
}
