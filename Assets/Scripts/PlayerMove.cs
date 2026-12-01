
using UnityEngine;
public class Playermove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 200f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    public bool rdwEnabled = false;
    public float curvatureGain = 0f;
    public float translationGain = 1f;
    float physicalDistance;
    float virtualDistance;
    public static float totalPhysicalDistance = 0f;
    public static float totalVirtualDistance = 0f;

    void Start()
    {
        rdwEnabled = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yRotation = transform.eulerAngles.y;
    }

    void Update()
    {
        if(!UiManager.isOptionPanelActive)
        {
            float forwardInput = Input.GetAxisRaw("Vertical");
            physicalDistance = forwardInput * moveSpeed * Time.deltaTime;
            virtualDistance = physicalDistance * (rdwEnabled ? translationGain : 1f);
            float extraYaw = rdwEnabled ? curvatureGain * physicalDistance : 0f;
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
            totalPhysicalDistance += Mathf.Abs(physicalDistance);
            totalVirtualDistance += Mathf.Abs(virtualDistance);

            yRotation += mouseX + extraYaw;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
            Vector3 direction = transform.forward;
            direction.y = 0f;
            direction.Normalize();
            transform.position += direction * virtualDistance;
        }
    }
}