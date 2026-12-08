using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DecorationManager : MonoBehaviour
{
    private MenuState state;
    [Header("UI")]
    [SerializeField] private Transform decoShop;
    [SerializeField] private DecoSlot prefab;
    [SerializeField] private GameObject panel;
    public void SetUp(MenuState state)
    {
        this.state = state;
        for (int i = 0; i < DecoDatabase.Instance.decorations.Length; i++)
        {
            DecoSlot slot = Instantiate(prefab, decoShop);
            slot.SetUp(DecoDatabase.Instance.decorations[i], this);
            StatisticsManager.UpdateMoney += slot.UpdateUI;
        }
    }
    public void Terminate()
    {
        if (decoShop == null)
        {
            return;
        }
        for (int i = 0; i < decoShop.childCount; i++)
        {
            if (decoShop.GetChild(i) == null)
            {
                continue;
            }
            StatisticsManager.UpdateMoney -= decoShop.GetChild(i).GetComponent<DecoSlot>().UpdateUI;
        }
    }
    public void OpenShop()
    {
        panel.SetActive(true);
        state.OpenShop();
    }
    public void CloseShop()
    {
        panel.SetActive(false);
        state.CloseShop();
    }
    [Header("Placement")]
    [SerializeField] private List<DecorationBase> bases = new();
    [SerializeField] private DecorationBase placing = null;
    [SerializeField] private Transform decoRoot;
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject menuScreen;
    [SerializeField] private GameObject placeScreen;
    [SerializeField] private Button placeButton;
    [SerializeField] private TextMeshProUGUI placeText;
    public void SpawnDecoration(DecorationSO so)
    {
        menuScreen.SetActive(false);
        placeScreen.SetActive(true);
        placing = Instantiate(so.prefab, decoRoot);

        placing.placement.SetActive(true);

        for (int d = 0; d < bases.Count; d++)
        {
            bases[d].placement.SetActive(true);
        }
    }
    private void Update()
    {
        if (placing == null)
        {
            return;
        }
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

#if UNITY_EDITOR
        if (!InputManager.touch.held)
        {
            return;
        }
#endif

        Ray ray = Camera.main.ScreenPointToRay(InputManager.touchPosition.value);
        RaycastHit[] hits = Physics.RaycastAll(ray, 100, LayerMask.GetMask("Floor"));
        if (hits.Length > 0)
        {
            Vector3 point = hits[0].point;
            Vector3 gridPos = grid.CellToWorld(grid.WorldToCell(point));
            gridPos.y = 0.5f;

            placing.transform.position = gridPos;
        }


        if (!placing.CanPlace())
        {
            placeButton.interactable = false;
            placeButton.targetGraphic.color = Color.red;
            placeText.color = Color.red;
            return;
        }

        placeButton.interactable = true;
        placeButton.targetGraphic.color = Color.green;
        placeText.color = Color.green;
    }

    public void PlaceDeco()
    {
        StatisticsManager.RemoveMoney(placing.decoSO.price);
        menuScreen.SetActive(true);
        placeScreen.SetActive(false);
        bases.Add(placing);
        placing = null;
        for (int d = 0; d < bases.Count; d++)
        {
            bases[d].placement.SetActive(false);
        }
    }
    public void CancelDeco()
    {
        menuScreen.SetActive(true);
        placeScreen.SetActive(false);
        Destroy(placing.gameObject);
        placing = null;
    }
    public void Rotate()
    {
        placing.transform.localEulerAngles += new Vector3(0, 90, 0);
    }
    public void HorizontalFlip()
    {
        placing.transform.localScale = new Vector3(placing.transform.localScale.x * -1, placing.transform.localScale.y, placing.transform.localScale.z);
    }
    public void VerticalFlip()
    {
        placing.transform.localScale = new Vector3(placing.transform.localScale.x, placing.transform.localScale.y, placing.transform.localScale.z * -1);
    }
}
