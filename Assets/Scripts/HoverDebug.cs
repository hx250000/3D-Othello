using UnityEngine;

/// <summary>
/// 鼠标悬停调试脚本
/// 用于验证鼠标悬停高亮功能是否正常工作
/// </summary>
public class HoverDebug : MonoBehaviour
{
    [Header("调试设置")]
    public bool enableDebugLogs = true;
    public bool showHoverInfo = true;
    
    private Board3DController boardController;
    
    void Start()
    {
        boardController = FindObjectOfType<Board3DController>();
        
        if (enableDebugLogs)
        {
            Debug.Log("🟡 HoverDebug: 鼠标悬停调试已启动");
            Debug.Log("🟡 请将鼠标悬停在棋盘单元上测试高亮效果");
            
            if (boardController != null)
            {
                Debug.Log($"🟡 找到Board3DController，highlightMaterial: {(boardController.highlightMaterial != null ? "已设置" : "未设置")}");
            }
            else
            {
                Debug.LogWarning("⚠️ 未找到Board3DController");
            }
        }
    }
    
    void Update()
    {
        if (!showHoverInfo) return;
        
        // 检测鼠标悬停
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out hit))
        {
            BoardUnit boardUnit = hit.collider.GetComponent<BoardUnit>();
            if (boardUnit != null)
            {
                // 显示悬停信息
                Debug.Log($"🟡 鼠标悬停在位置: {boardUnit.Position}, 棋子类型: {boardUnit.CurrentPieceType}");
            }
        }
    }
    
    // 在Inspector中显示当前状态
    void OnGUI()
    {
        if (!showHoverInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("🟡 鼠标悬停调试信息", GUI.skin.box);
        
        if (boardController != null)
        {
            GUILayout.Label($"Board3DController: 已找到");
            GUILayout.Label($"HighlightMaterial: {(boardController.highlightMaterial != null ? "已设置" : "未设置")}");
        }
        else
        {
            GUILayout.Label("Board3DController: 未找到");
        }
        
        GUILayout.Label("将鼠标悬停在棋盘单元上测试高亮效果");
        GUILayout.EndArea();
    }
} 