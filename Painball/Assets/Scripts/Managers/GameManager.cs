using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private GameState activeState;

    public MenuState menuState;
    public PlayState playState;
    public DeadState deadState;

    private void OnEnable()
    {
        menuState.Initialize(this);
        playState.Initialize(this);
        deadState.Initialize(this);
    }
    private void OnDisable()
    {
        menuState.Terminate();
        playState.Terminate();
        deadState.Terminate();
    }
    private void Awake()
    {
        instance = this;

        activeState = menuState;
    }
    private void Start()
    {
        activeState.Start();
    }
    private void Update()
    {
        activeState.Update();
    }
    public void ChangeState(GameState newState)
    {
        if (activeState == newState) return;
        activeState.End();
        activeState = newState;
        activeState.Start();
    }
}

[Serializable]
public abstract class GameState
{
    protected GameManager manager;
    public virtual void Initialize(GameManager manager)
    {
        this.manager = manager;
        StatisticsManager.UpdateMoney += UpdateMoney;
        StatisticsManager.UpdateScore += UpdateScore;
    }
    public abstract void Start();
    public abstract void Update();
    public abstract void End();
    public virtual void Terminate()
    {
        StatisticsManager.UpdateMoney -= UpdateMoney;
        StatisticsManager.UpdateScore -= UpdateScore;
    }
    public abstract void UpdateMoney(int money);
    public abstract void UpdateScore(int score);
}