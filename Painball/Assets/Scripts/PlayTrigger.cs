using UnityEngine;

public class PlayTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        GameManager.instance.ChangeState(GameManager.instance.playState);
        BallManager.instance.SetBallInPlay(other.transform);
    }
}
