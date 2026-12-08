using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ScrollMagnet : MonoBehaviour
{
    [SerializeField] private InputActionAsset asset;
    private InputAction click;
    [SerializeField] private int startMagnetIndex = 0;
    [SerializeField] private int endMagnetIndex = 3;
    [SerializeField] private int magnetTargetMultiplier = 1000;
    [SerializeField] private float magnetStrength = 1;
    private RectTransform rect;
    private HorizontalLayoutGroup layoutGroup;
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        layoutGroup = GetComponent<HorizontalLayoutGroup>();
        click = asset.FindAction("Click");
    }
    void Update()
    {
        int adjustment = (int)(endMagnetIndex * 0.5f * magnetTargetMultiplier);
        if (click.IsPressed()) { return; }
        if ((rect.anchoredPosition.x - adjustment) % magnetTargetMultiplier == 0) { return; }

        float index = -Mathf.Clamp((rect.anchoredPosition.x - adjustment) / magnetTargetMultiplier, -endMagnetIndex, startMagnetIndex);
        float target = (-Mathf.RoundToInt(index) * magnetTargetMultiplier) + adjustment;

        rect.anchoredPosition = new Vector2(
            rect.anchoredPosition.x + ((target - rect.anchoredPosition.x) * Time.deltaTime * magnetStrength),
            rect.anchoredPosition.y);
    }
    public void Start()
    {
        startMagnetIndex = 0;
        endMagnetIndex = transform.childCount - 1;
        int padding = layoutGroup.padding.right + layoutGroup.padding.left;
        int itemSize = (int)rect.sizeDelta.x - padding;
        int magnetsCount = endMagnetIndex - startMagnetIndex + 1;
        magnetTargetMultiplier = (int)(rect.sizeDelta.x - padding + layoutGroup.spacing);
        int width = (int)(padding + magnetsCount * itemSize + (magnetsCount - 1) * layoutGroup.spacing);
        rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
        magnetStrength = magnetTargetMultiplier * 0.025f;
    }
}
