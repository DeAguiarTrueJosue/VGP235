using UnityEngine;

public class DeathTrigger : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        BallManager.instance.SetBallNotInPlay(other.transform);
    }
}
