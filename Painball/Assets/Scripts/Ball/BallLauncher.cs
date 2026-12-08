using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    public bool active = false;
    [SerializeField] private Rigidbody cube;
    [SerializeField] private Transform capsule;
    private BoxCollider col;
    private const float target = 3.5f;
    private float currentPull = 3.5f;
    private float currentSpeed = 0f;

    private int totalPull = 0;

    private void Awake()
    {
        col = GetComponent<BoxCollider>();
        currentPull = target;
    }

    private void Start()
    {
        totalPull = (int)(Camera.main.pixelHeight * 0.25f);
    }

    private void Update()
    {
        if (!InputManager.touch.held || !active)
        {
            currentSpeed += (target - currentPull) * Time.deltaTime;
            currentSpeed *= 0.99f;
            currentPull += currentSpeed + Time.deltaTime;
        }
        else
        {
            currentSpeed = 0f;
            currentPull += InputManager.deltaTouchPosition.value.y / totalPull * target;
        }

        if (currentPull < 0)
        {
            col.enabled = false;
            currentPull = 0;
        }
        else if (currentPull > target)
        {
            col.enabled = true;
        }
        cube.MovePosition(new Vector3(cube.position.x, cube.position.y, transform.position.z + currentPull));
        capsule.position = new Vector3(capsule.position.x, capsule.position.y, transform.position.z + currentPull / 3);
        capsule.localScale = new Vector3(capsule.localScale.x, capsule.localPosition.z * 2, capsule.localScale.z);
    }
}
