using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class DeadState : GameState
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject highscorePanel;
    [SerializeField] private GameObject scorePanel;
    [SerializeField] private TextMeshProUGUI highscoreText;

    public override void Initialize(GameManager manager)
    {
        base.Initialize(manager);

        continueButton.onClick.AddListener(Continue);
    }
    public override void Terminate()
    {
        base.Terminate();

        continueButton.onClick.RemoveListener(Continue);
    }
    public override void Start()
    {
        panel.SetActive(true);
        bool highscored = StatisticsManager.CompareScores();
        if (highscored)
        {
            highscorePanel.SetActive(true);
            scorePanel.SetActive(false);
        }
        else
        {
            highscorePanel.SetActive(false);
            scorePanel.SetActive(true);
            highscoreText.text = "HIGHSCORE\n" + StatisticsManager.Highscore.ToString();
        }
    }

    public override void Update()
    {
    }

    public override void End()
    {
        panel.SetActive(false);
    }

    public override void UpdateMoney(int money)
    {
    }

    public override void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }

    private void Continue()
    {
        manager.ChangeState(manager.menuState);
    }
}