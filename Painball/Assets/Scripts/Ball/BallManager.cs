using UnityEngine;

public class BallManager : MonoBehaviour
{
    public static BallManager instance;
    private void Awake()
    {
        instance = this;
    }
    [SerializeField] private BallController ball;
    [SerializeField] private Transform ballsInPlay;
    public int ballsInPlayCount
    {
        get
        {
            return ballsInPlay.childCount;
        }
    }
    [SerializeField] private Transform ballsNotInPlay;
    public void SpawnBall(Vector3 position)
    {
        Instantiate(ball, position, Quaternion.identity, ballsNotInPlay);
    }
    public void SpawnBallInPlay(Vector3 position, Vector3 force)
    {
        BallController newBall = Instantiate(ball, position, Quaternion.identity, ballsNotInPlay);
        newBall.Launch(force);
    }
    public void SetBallInPlay(Transform ball)
    {
        ball.SetParent(ballsInPlay);
    }
    public void SetBallNotInPlay(Transform ball)
    {
        ball.SetParent(ballsNotInPlay);
    }
    public void ResetBoard()
    {
        for (int i = 0; i < ballsInPlay.childCount; i++)
        {
            Destroy(ballsInPlay.GetChild(i).gameObject);
        }
        for (int i = 0; i < ballsNotInPlay.childCount - 1; i++)
        {
            Destroy(ballsNotInPlay.GetChild(i).gameObject);
        }
        if (ballsNotInPlay.childCount < 1)
        {
            SpawnBall(new Vector3(6.5f, 1, -12.5f));
        }
    }
}
