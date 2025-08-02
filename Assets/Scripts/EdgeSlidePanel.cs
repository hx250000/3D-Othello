
using UnityEngine;
using UnityEngine.EventSystems;

public class EdgeSlidePanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum Edge { Left, Right, Top, Bottom }
    public Edge attachedEdge = Edge.Left;

    public float slideSpeed = 5f;
    public Vector2 hiddenPosition;
    public Vector2 shownPosition;

    private RectTransform rectTransform;
    private bool isSliding = false;
    private bool isOn = false;
    private Vector2 targetPosition;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        SetInitialPosition();
    }

    void Update()
    {
        if (isOn && !isSliding)
        {
            targetPosition = shownPosition;
            isSliding = true;
        }
        else if (!isOn)
        {
            targetPosition = hiddenPosition;
            isSliding = true;
        }

        if (isSliding)
        {
            SlidePanel();
        }
    }

    void SetInitialPosition()
    {
        // Set the initial hidden position based on the attached edge
        switch (attachedEdge)
        {
            case Edge.Left:
                hiddenPosition = new Vector2(-rectTransform.rect.width, 0);
                shownPosition = Vector2.zero;
                break;
            case Edge.Right:
                hiddenPosition = new Vector2(rectTransform.rect.width, 0);
                shownPosition = Vector2.zero;
                break;
            case Edge.Top:
                hiddenPosition = new Vector2(0, rectTransform.rect.height);
                shownPosition = Vector2.zero;
                break;
            case Edge.Bottom:
                hiddenPosition = new Vector2(0, -rectTransform.rect.height);
                shownPosition = Vector2.zero;
                break;
        }

        rectTransform.anchoredPosition = hiddenPosition;
    }

    bool IsMouseNearEdge()
    {
        switch (attachedEdge)
        {
            case Edge.Left:
                return Input.mousePosition.x < 10;
            case Edge.Right:
                return Input.mousePosition.x > Screen.width - 10;
            case Edge.Top:
                return Input.mousePosition.y > Screen.height - 10;
            case Edge.Bottom:
                return Input.mousePosition.y < 10;
            default:
                return false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 当鼠标进入面板时，显示面板
        isOn= true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        // 当鼠标离开面板时，隐藏面板
        isOn= false;
    }

    void SlidePanel()
    {
        rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetPosition, slideSpeed * Time.deltaTime);

        if (Vector2.Distance(rectTransform.anchoredPosition, targetPosition) < 0.1f)
        {
            rectTransform.anchoredPosition = targetPosition;
            isSliding = false;
        }
    }
}
