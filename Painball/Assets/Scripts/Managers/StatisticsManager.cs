public class StatisticsManager
{
    private static StatisticsManager Instance
    {
        get
        {
            return instance ??= new StatisticsManager();
        }
    }
    private int highscore = 0;
    private int score = 0;
    private int money = 0;
    public delegate void UpdateUI(int total);
    private static UpdateUI updateMoney;
    public static UpdateUI UpdateMoney
    {
        get { return updateMoney; }
        set
        { 
            updateMoney = value;
            updateMoney?.Invoke(Instance.money);
        }
    }
    private static UpdateUI updateScore;
    public static UpdateUI UpdateScore
    {
        get { return updateScore; }
        set
        {
            updateScore = value;
            updateScore?.Invoke(Instance.score);
        }
    }
    private static StatisticsManager instance;
    public static int Score
    {
        get
        {
            return Instance.score;
        }
    }
    public static int Highscore
    {
        get
        {
            return Instance.highscore;
        }
    }
    public static int Money
    {
        get
        {
            return Instance.money;
        }
    }
    public static void AddMoney(int money)
    {
        Instance.money += money;
        updateMoney(Instance.money);
    }
    public static void RemoveMoney(int money)
    {
        Instance.money -= money;
        updateMoney(Instance.money);
    }
    public static void AddScore(int score)
    {
        Instance.score += score;
        updateScore(Instance.score);
    }
    public static bool CompareScores()
    {
        if (Instance.score > Instance.highscore)
        {
            Instance.highscore = Instance.score;
            return true;
        }
        return false;
    }
    public static void ResetScore()
    {
        Instance.score = 0;
        updateScore(Instance.score);
    }
}
