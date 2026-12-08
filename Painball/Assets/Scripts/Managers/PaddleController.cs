using UnityEngine;
using UnityEngine.EventSystems;

public class PaddleController : MonoBehaviour
{
    public bool active = false;
    private float halfCameraWidth;
    public float rotationSpeed = 10;
    public Rigidbody paddleLeft;
    private float currentLeftRotaion = 30;
    public Vector2 paddleLeftLimits = new(30f, 5f);
    public Rigidbody paddleRight;
    private float currentRightRotaion = 0;
    public Vector2 paddleRightLimits = new(-30f, -5f);
    private void Start()
    {
        halfCameraWidth = Camera.main.pixelWidth * 0.5f;
    }
    private void Update()
    {
        if (!active)
        {
            currentLeftRotaion += rotationSpeed * Time.deltaTime;
            currentLeftRotaion = Mathf.Clamp(currentLeftRotaion, paddleLeftLimits.y, paddleLeftLimits.x);
            paddleLeft.MoveRotation(Quaternion.Euler(new Vector3(0, currentLeftRotaion, 0)));

            currentRightRotaion -= rotationSpeed * Time.deltaTime;
            currentRightRotaion = Mathf.Clamp(currentRightRotaion, paddleRightLimits.x, paddleRightLimits.y);
            paddleRight.MoveRotation(Quaternion.Euler(new Vector3(0, currentRightRotaion, 0)));
            return;
        }
        if (InputManager.touch.held && InputManager.touchPosition.value.x <= halfCameraWidth)
        {
            currentLeftRotaion -= rotationSpeed * Time.deltaTime;
            currentLeftRotaion = Mathf.Clamp(currentLeftRotaion, paddleLeftLimits.y, paddleLeftLimits.x);
            paddleLeft.MoveRotation(Quaternion.Euler(new Vector3(0, currentLeftRotaion, 0)));
        }
        else
        {
            currentLeftRotaion += rotationSpeed * Time.deltaTime;
            currentLeftRotaion = Mathf.Clamp(currentLeftRotaion, paddleLeftLimits.y, paddleLeftLimits.x);
            paddleLeft.MoveRotation(Quaternion.Euler(new Vector3(0, currentLeftRotaion, 0)));
        }
        if (InputManager.touch.held && InputManager.touchPosition.value.x >= halfCameraWidth)
        {
            currentRightRotaion += rotationSpeed * Time.deltaTime;
            currentRightRotaion = Mathf.Clamp(currentRightRotaion, paddleRightLimits.x, paddleRightLimits.y);
            paddleRight.MoveRotation(Quaternion.Euler(new Vector3(0, currentRightRotaion, 0)));
        }
        else
        {
            currentRightRotaion -= rotationSpeed * Time.deltaTime;
            currentRightRotaion = Mathf.Clamp(currentRightRotaion, paddleRightLimits.x, paddleRightLimits.y);
            paddleRight.MoveRotation(Quaternion.Euler(new Vector3(0, currentRightRotaion, 0)));
        }
    }
}
