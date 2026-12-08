using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DecoSlot : MonoBehaviour
{
    private DecorationManager manager;
    private DecorationSO so;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI priceText;
    public void SetUp(DecorationSO decorationSO, DecorationManager manager)
    {
        this.manager = manager;
        so = decorationSO;
        nameText.text = so.name;
        statsText.text =
            $"Value: {so.stats.value}\n" +
            $"Multiplier: {so.stats.multiplier}\n" +
            $"Crit Chance: {so.stats.critChance}\n" +
            $"Crit Multiplier: {so.stats.critMultiplier}\n" +
            $"Value To Ball: {so.stats.addToBallValue}\n" +
            $"Multiplier To Ball: {so.stats.addToBallMultiplier}";
        descriptionText.text = so.description;
        priceText.text = so.price.ToString();
    }
    public void UpdateUI(int money)
    {
        if (so.price <= money)
        {
            buyButton.targetGraphic.color = Color.green;
            buyButton.interactable = true;
            priceText.color = Color.green;
        }
        else
        {
            buyButton.targetGraphic.color = Color.red;
            buyButton.interactable = false;
            priceText.color = Color.red;
        }
    }
    public void SpawnDeco()
    {
        manager.SpawnDecoration(so);
    }
}
