using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public static PaddleController instance;
    private void Awake()
    {
        instance = this;
    }
    public float rotationSpeed = 10;
    public bool pressedLeft = false;
    public Rigidbody paddleLeft;
    public float currentLeftRotaion = 30;
    public Vector2 paddleLeftLimits = new(30f, 5f);
    private bool pressedRight = false;
    public Rigidbody paddleRight;
    private float currentRightRotaion = 0;
    public Vector2 paddleRightLimits = new(-30f, -5f);
    private void Update()
    {
        if (pressedLeft)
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
        if (pressedRight)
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
