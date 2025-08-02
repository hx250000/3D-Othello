using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIDiagnostic : MonoBehaviour
{
    [Header("诊断设置")]
    public bool runDiagnosticOnStart = true;
    public bool showDetailedInfo = true;
    
    void Start()
    {
        if (runDiagnosticOnStart)
        {
            RunDiagnostic();
        }
    }
    
    [ContextMenu("运行UI诊断")]
    public void RunDiagnostic()
    {
        Debug.Log("[UIDiagnostic]=== UI诊断开始 ===");
        
        // 检查Canvas
        CheckCanvas();
        
        // 检查Player组件
        CheckPlayer();
        
        // 检查CurrentPlayerDisplay
        CheckCurrentPlayerDisplay();
        
        // 检查TextMeshPro
        CheckTextMeshPro();
        
        Debug.Log("[UIDiagnostic]=== UI诊断完成 ===");
    }
    
    void CheckCanvas()
    {
        Debug.Log("[UIDiagnostic]--- 检查Canvas ---");
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[UIDiagnostic]❌ 没有找到Canvas组件！");
            return;
        }
        
        Debug.Log($"[UIDiagnostic]✅ 找到Canvas: {canvas.name}");
        Debug.Log($"[UIDiagnostic]   - Render Mode: {canvas.renderMode}");
        Debug.Log($"[UIDiagnostic]   - Active: {canvas.gameObject.activeInHierarchy}");
        Debug.Log($"[UIDiagnostic]   - Enabled: {canvas.enabled}");
        
        // 检查Canvas Scaler
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            Debug.Log($"[UIDiagnostic]   - UI Scale Mode: {scaler.uiScaleMode}");
        }
    }
    
    void CheckPlayer()
    {
        Debug.Log("[UIDiagnostic]--- 检查Player组件 ---");
        Player player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("[UIDiagnostic]❌ 没有找到Player组件！");
            return;
        }
        
        Debug.Log($"[UIDiagnostic]✅ 找到Player: {player.name}");
        Debug.Log($"[UIDiagnostic]   - Active: {player.gameObject.activeInHierarchy}");
        Debug.Log($"[UIDiagnostic]   - Enabled: {player.enabled}");
        Debug.Log($"[UIDiagnostic]   - Current Step: {player.currentStep}");
        Debug.Log($"[UIDiagnostic]   - Current Piece Type: {player.currentPieceType}");
    }
    
    void CheckCurrentPlayerDisplay()
    {
        Debug.Log("[UIDiagnostic]--- 检查CurrentPlayerDisplay ---");
        CurrentPlayerDisplay display = FindObjectOfType<CurrentPlayerDisplay>();
        if (display == null)
        {
            Debug.LogError("[UIDiagnostic]❌ 没有找到CurrentPlayerDisplay组件！");
            return;
        }
        
        Debug.Log($"[UIDiagnostic]✅ 找到CurrentPlayerDisplay: {display.name}");
        Debug.Log($"[UIDiagnostic]   - Active: {display.gameObject.activeInHierarchy}");
        Debug.Log($"[UIDiagnostic]   - Enabled: {display.enabled}");
        
        // 检查Player Text组件
        if (display.playerText == null)
        {
            Debug.LogError("[UIDiagnostic]❌ Player Text组件未设置！");
        }
        else
        {
            Debug.Log($"[UIDiagnostic]✅ Player Text组件已设置: {display.playerText.name}");
            Debug.Log($"[UIDiagnostic]   - Text: {display.playerText.text}");
            Debug.Log($"[UIDiagnostic]   - Color: {display.playerText.color}");
            Debug.Log($"[UIDiagnostic]   - Active: {display.playerText.gameObject.activeInHierarchy}");
        }
        
        // 检查RectTransform
        RectTransform rectTransform = display.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            Debug.Log($"[UIDiagnostic]✅ RectTransform设置:");
            Debug.Log($"[UIDiagnostic]   - Anchor Min: {rectTransform.anchorMin}");
            Debug.Log($"[UIDiagnostic]   - Anchor Max: {rectTransform.anchorMax}");
            Debug.Log($"[UIDiagnostic]   - Pivot: {rectTransform.pivot}");
            Debug.Log($"[UIDiagnostic]   - Anchored Position: {rectTransform.anchoredPosition}");
            Debug.Log($"[UIDiagnostic]   - Size Delta: {rectTransform.sizeDelta}");
        }
    }
    
    void CheckTextMeshPro()
    {
        Debug.Log("[UIDiagnostic]--- 检查TextMeshPro ---");
        TextMeshProUGUI[] texts = FindObjectsOfType<TextMeshProUGUI>();
        Debug.Log($"[UIDiagnostic]找到 {texts.Length} 个TextMeshProUGUI组件");
        
        foreach (var text in texts)
        {
            Debug.Log($"[UIDiagnostic]   - {text.name}: {text.text}");
        }
    }
    
    [ContextMenu("强制更新显示")]
    public void ForceUpdateDisplay()
    {
        CurrentPlayerDisplay display = FindObjectOfType<CurrentPlayerDisplay>();
        if (display != null)
        {
            Debug.Log("[UIDiagnostic]强制更新显示...");
            // 这里可以调用显示更新方法
        }
        else
        {
            Debug.LogError("[UIDiagnostic]没有找到CurrentPlayerDisplay组件"); 
        }
    }
} 