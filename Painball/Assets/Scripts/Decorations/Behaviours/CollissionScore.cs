using UnityEngine;

public class CollissionScore : DecorationBehavior
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            BallController ball = collision.gameObject.GetComponent<BallController>();
            ball.value += decoSO.stats.addToBallValue;
            ball.multiplier += decoSO.stats.addToBallMultiplier;
            int moreScore = (int)((Random.Range(0f, 1f) < decoSO.stats.critChance ? decoSO.stats.critMultiplier : 1f)
                * (decoSO.stats.multiplier + ball.multiplier) * (decoSO.stats.value + ball.value));
            StatisticsManager.AddScore(moreScore);
        }
    }
}
