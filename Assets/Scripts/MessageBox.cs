using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MessageBox : MonoBehaviour
{
    public GameObject messageBoxPrefab; // 引用你的提示框Prefab
    public GameObject canvas;
    private const string DefaultMessageText = "Tips";
    private static readonly Vector2 DefaultBoxSize = new Vector2(300, 200);
    private const string DefaultButtonText = "OK";

    // 调用此方法来显示提示框
    public void ShowMessageBox(string messageText = DefaultMessageText,string buttonText = DefaultButtonText)
    {
        /*if (boxSize == default)
        {
            boxSize = DefaultBoxSize;
        }*/
        // 实例化Prefab
        GameObject box = Instantiate(messageBoxPrefab, transform);
        box.transform.SetParent(canvas.transform);

        // 获取并设置提示文字
        TextMeshProUGUI message = box.GetComponent<PopUp>().PopUpText;
        if (message != null)
        {
            message.text = messageText;
            Debug.Log("infunc:message.text:"+message.text);
        }

        /*// 获取并设置提示框大小
        RectTransform boxRect = box.GetComponent<RectTransform>();
        if (boxRect != null)
        {
            boxRect.sizeDelta = boxSize;
        }*/

        // 获取并设置按钮文字
        Button button = box.GetComponent<Button>();
        if (button != null)
        {
            Text buttonTxt = button.GetComponent<Text>();
            if (buttonTxt != null)
            {
                buttonTxt.text = buttonText;
            }

            button.onClick.AddListener(() => CloseMessageBox(box));
        }
    }

    private void CloseMessageBox(GameObject box)
    {
        Destroy(this.gameObject);
    }
}
