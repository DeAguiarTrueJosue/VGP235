using System;
using TMPro;
using UnityEngine;

[Serializable]
public class PlayState : GameState
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private PaddleController paddleController;
    public override void Start()
    {
        panel.SetActive(true);
        StatisticsManager.ResetScore();
        paddleController.active = true;
    }

    public override void Update()
    {
        if (BallManager.instance.ballsInPlayCount == 0)
        {
            manager.ChangeState(manager.deadState);
        }
    }

    public override void End()
    {
        panel.SetActive(false);
        paddleController.active = false;
        StatisticsManager.AddMoney(StatisticsManager.Score);
    }

    public override void UpdateMoney(int money)
    {
        
    }

    public override void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }
}