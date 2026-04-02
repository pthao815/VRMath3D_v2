using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    float xRotation = 0f;
    float yRotation = 0f;

    void Update()
    {
        // Chỉ xoay khi giữ chuột phải
        if (Input.GetMouseButton(1)) 
        {
            // Khóa và ẩn con trỏ khi đang xoay
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            yRotation += mouseX;

            transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
        else
        {
            // Thả con trỏ để có thể click nút Menu
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}