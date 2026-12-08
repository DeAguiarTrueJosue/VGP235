using UnityEngine;

public class CollissionKnockback : DecorationBehavior
{
    [SerializeField] private float bounciness = 1.2f;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            BallController ball = collision.gameObject.GetComponent<BallController>();
            Vector3 direction = (ball.transform.position - transform.position).normalized
                * ball.GetComponent<Rigidbody>().linearVelocity.magnitude * bounciness;
            ball.Launch(direction);
        }
    }
}
