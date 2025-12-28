using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    public float mouseSensitivity = 100f; // حساسية حركة الماوس
    public Transform playerBody;          // جسم اللاعب للتحكم في الدوران
    private float xRotation = 0f;          // لتخزين دوران الكاميرا للأعلى والأسفل

    void Start()
    {
        // قفل مؤشر الماوس في منتصف الشاشة
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // قراءة حركة الماوس
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // تدوير الكاميرا للأعلى والأسفل
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // منع الكاميرا من الدوران بشكل كامل

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // تدوير جسم اللاعب
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
