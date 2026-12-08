using UnityEngine;

[CreateAssetMenu(fileName = "Database", menuName = "Deco Database", order = 0)]
public class DecoDatabase : ScriptableObject
{
    private static DecoDatabase instance = null;
    public static DecoDatabase Instance
    {
        get
        {
            if (instance == null)
            {
                instance = (DecoDatabase)Resources.Load("Database");
            }
            return instance;
        }
    }
    public DecorationSO[] decorations = new DecorationSO[0];
}
