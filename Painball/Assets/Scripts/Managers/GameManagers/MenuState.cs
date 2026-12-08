using System;
using TMPro;
using UnityEngine;

[Serializable]
public class MenuState : GameState
{
    [SerializeField] private GameObject panel;
    [SerializeField] private BallLauncher launcher;
    [SerializeField] private TextMeshProUGUI currentMoney;
    [SerializeField] private TextMeshProUGUI highscore;
    [SerializeField] private DecorationManager decoManager;
    public override void Initialize(GameManager manager)
    {
        base.Initialize(manager);

        decoManager.SetUp(this);
    }
    public override void Terminate()
    {
        base.Terminate();

        decoManager.Terminate();
    }
    public override void Start()
    {
        panel.SetActive(true);
        launcher.active = true;
        BallManager.instance.ResetBoard();
        highscore.text = "HIGHSCORE\n" + StatisticsManager.Highscore.ToString();
    }

    public override void Update()
    {
    }

    public override void End()
    {
        panel.SetActive(false);
        launcher.active = false;
    }

    public override void UpdateMoney(int money)
    {
        currentMoney.text = "$" + money.ToString();
    }

    public override void UpdateScore(int score)
    {
        
    }
    public void OpenShop()
    {
        launcher.active = false;
    }
    public void CloseShop()
    {
        launcher.active = true;
    }
}