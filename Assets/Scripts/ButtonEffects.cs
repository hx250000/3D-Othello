using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public class ButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,IPointerUpHandler
{
    private Vector3 originalScale; // 按钮原始大小
    private Color originalColor; // 按钮原始颜色

    void Start()
    {
        // 初始化按钮的原始大小和颜色
        originalScale = transform.localScale;
        originalColor = GetComponent<Image>().color;
    }

    // 当鼠标指针进入按钮时
    public void OnPointerEnter(PointerEventData eventData)
    {
        // 放大按钮
        transform.localScale = originalScale * 1.1f;
    }

    // 当鼠标指针离开按钮时
    public void OnPointerExit(PointerEventData eventData)
    {
        // 恢复按钮原始大小
        transform.localScale = originalScale;
    }

    // 当按钮被点击时
    // 当鼠标按下按钮时
    public void OnPointerDown(PointerEventData eventData)
    {
        // 改变按钮颜色
        //GetComponent<Image>().color = Color.green; // 设置按下时的颜色
    }

    // 当鼠标松开按钮时
    public void OnPointerUp(PointerEventData eventData)
    {
        // 恢复按钮原始颜色
        //GetComponent<Image>().color = originalColor;
    }
    
    public void OnDestroyButtonClick()
    {
        DestroyImmediate(this.transform.parent.gameObject);
    }

    public void OnDisactiveButtonClick()
    {
        this.transform.parent.gameObject.SetActive(false);
    }
}

