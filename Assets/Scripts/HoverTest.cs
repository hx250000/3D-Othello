using UnityEngine;

/// <summary>
/// 鼠标悬停高亮功能测试脚本
/// 用于验证BoardUnit的鼠标悬停高亮功能是否正常工作
/// </summary>
public class HoverTest : MonoBehaviour
{
    [Header("测试设置")]
    public bool enableDebugLogs = true;
    
    void Start()
    {
        if (enableDebugLogs)
        {
            Debug.Log("🟡 HoverTest: 鼠标悬停高亮测试已启动");
            Debug.Log("🟡 请将鼠标悬停在棋盘单元上测试高亮效果");
        }
    }
    
    void Update()
    {
        // 检测鼠标悬停
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out hit))
        {
            BoardUnit boardUnit = hit.collider.GetComponent<BoardUnit>();
            if (boardUnit != null && enableDebugLogs)
            {
                Debug.Log($"🟡 鼠标悬停在位置: {boardUnit.Position}");
            }
        }
    }
} 