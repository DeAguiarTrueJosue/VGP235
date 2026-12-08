using System;
using UnityEngine;

public class BallController : MonoBehaviour
{
    private Rigidbody rb;
    public int value = 1;
    public float multiplier = 1f;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void Launch(Vector3 velocity)
    {
        rb.linearVelocity = velocity;
    }
    public void Update()
    {
        if (transform.parent.name == "InPlay")
        {
            if (rb.linearVelocity.sqrMagnitude < 0.0001f)
            {
                Destroy(gameObject);
            }
        }
    }
}