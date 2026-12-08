using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Deco",menuName = "Decoration SO", order = 0)]
public class DecorationSO : ScriptableObject
{
    public string decoName = "";
    public string description = "";
    public int price = 100;
    public DecorationBase prefab;
    public DecoStats stats;
}

[Serializable]
public class DecoStats
{
    public int value = 0;
    public float multiplier = 0f;
    public int critChance = 0;
    public float critMultiplier = 2f;
    public int addToBallValue = 0;
    public float addToBallMultiplier = 0;
}