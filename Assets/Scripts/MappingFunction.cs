using UnityEngine;

public class MappingFunction : MonoBehaviour
{
    float moveSpeed = 1f;
    float mouseSensitivity = 200f;
    float xRotation = 0f;
    float yRotation = 0f;
    [SerializeField] private GameObject warningPanel;
    [SerializeField] private float boundaryX = 0.43f;
    [SerializeField] private float boundaryZ = 0.43f;
    [SerializeField] private float playerRadius = 0.03f;
    [SerializeField] private float warningDistance = 0.015f;
    void Start()
    {
        
    }

    void Update()
    {
        PlayerMovement();
        PlayerRotation();
        CheckBoundary();
    }
    void PlayerMovement()
    {
        float forwardInput = Input.GetAxisRaw("Vertical");

        Vector3 direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();

        transform.position += direction * forwardInput * moveSpeed * Time.deltaTime;
    }
    void PlayerRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        yRotation += mouseX;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = UnityEngine.Quaternion.Euler(xRotation, 0f, 0f);
        transform.rotation = UnityEngine.Quaternion.Euler(0f, yRotation, 0f);
    }
    void CheckBoundary()
    {
        Vector3 pos = transform.localPosition;
        bool nearWall =
            Mathf.Abs(pos.x) >= boundaryX - playerRadius - warningDistance ||
            Mathf.Abs(pos.z) >= boundaryZ - playerRadius - warningDistance;
        warningPanel.SetActive(nearWall);
    }
}
