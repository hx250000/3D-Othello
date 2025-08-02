using UnityEngine;

public class DetailedDiagnostic : MonoBehaviour
{
    [ContextMenu("详细诊断CurrentPlayerDisplay")]
    public void DetailedDiagnosticCurrentPlayerDisplay()
    {
        Debug.Log("=== 详细诊断开始 ===");
        
        // 1. 检查CurrentPlayerDisplay GameObject
        CurrentPlayerDisplay display = FindObjectOfType<CurrentPlayerDisplay>();
        if (display == null)
        {
            Debug.LogError("❌ 找不到CurrentPlayerDisplay组件！");
            return;
        }
        
        Debug.Log($"✅ 找到CurrentPlayerDisplay: {display.name}");
        Debug.Log($"   - GameObject激活状态: {display.gameObject.activeInHierarchy}");
        Debug.Log($"   - 脚本启用状态: {display.enabled}");
        
        // 2. 检查Player Text引用
        if (display.playerText == null)
        {
            Debug.LogError("❌ Player Text引用为null！");
        }
        else
        {
            Debug.Log($"✅ Player Text已设置: {display.playerText.name}");
            Debug.Log($"   - Text组件激活状态: {display.playerText.gameObject.activeInHierarchy}");
            Debug.Log($"   - Text组件启用状态: {display.playerText.enabled}");
        }
        
        // 3. 检查Player组件
        Player player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.Log("⚠️ 找不到Player组件（游戏可能未开始）");
        }
        else
        {
            Debug.Log($"✅ 找到Player组件: {player.name}");
            Debug.Log($"   - Player激活状态: {player.gameObject.activeInHierarchy}");
            Debug.Log($"   - Player启用状态: {player.enabled}");
            Debug.Log($"   - 当前棋子类型: {player.currentPieceType}");
        }
        
        // 4. 检查Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("❌ 找不到Canvas！");
        }
        else
        {
            Debug.Log($"✅ 找到Canvas: {canvas.name}");
            Debug.Log($"   - Canvas激活状态: {canvas.gameObject.activeInHierarchy}");
            Debug.Log($"   - Canvas启用状态: {canvas.enabled}");
        }
        
        Debug.Log("=== 详细诊断完成 ===");
    }
    
    [ContextMenu("强制触发CurrentPlayerDisplay更新")]
    public void ForceUpdateCurrentPlayerDisplay()
    {
        CurrentPlayerDisplay display = FindObjectOfType<CurrentPlayerDisplay>();
        if (display == null)
        {
            Debug.LogError("找不到CurrentPlayerDisplay组件！");
            return;
        }
        
        // 尝试调用UpdateDisplay方法
        Debug.Log("尝试强制更新CurrentPlayerDisplay...");
        
        // 使用反射调用私有方法
        var method = typeof(CurrentPlayerDisplay).GetMethod("UpdateDisplay", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (method != null)
        {
            method.Invoke(display, null);
            Debug.Log("✅ 成功调用UpdateDisplay方法");
        }
        else
        {
            Debug.LogError("❌ 无法找到UpdateDisplay方法");
        }
    }
} 