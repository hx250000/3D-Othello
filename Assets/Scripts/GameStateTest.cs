using UnityEngine;

/// <summary>
/// 游戏状态测试脚本
/// 用于验证游戏开始前后的状态变化
/// </summary>
public class GameStateTest : MonoBehaviour
{
    [Header("调试设置")]
    public bool enableDebugLogs = true;
    public bool showGameState = true;
    
    private Player player;
    private Board3DController boardController;
    
    void Start()
    {
        player = FindObjectOfType<Player>();
        boardController = FindObjectOfType<Board3DController>();
        
        if (enableDebugLogs)
        {
            Debug.Log("🔍 GameStateTest: 游戏状态测试已启动");
            LogGameState();
        }
    }
    
    void Update()
    {
        if (!showGameState) return;
        
        // 按 G 键查看当前游戏状态
        if (Input.GetKeyDown(KeyCode.G))
        {
            LogGameState();
        }
    }
    
    void LogGameState()
    {
        bool isGameStarted = player != null && player.gameObject.activeInHierarchy;
        
        Debug.Log($"🔍 游戏状态检查:");
        Debug.Log($"  - Player组件存在: {player != null}");
        Debug.Log($"  - Player组件激活: {(player != null ? player.gameObject.activeInHierarchy : false)}");
        Debug.Log($"  - 游戏已开始: {isGameStarted}");
        Debug.Log($"  - Board3DController存在: {boardController != null}");
        
        if (boardController != null)
        {
            Debug.Log($"  - BoardUnit数量: {boardController.boardUnits.Count}");
        }
    }
    
    // 在Inspector中显示当前状态
    void OnGUI()
    {
        if (!showGameState) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 400, 150));
        GUILayout.Label("🔍 游戏状态测试", GUI.skin.box);
        
        bool isGameStarted = player != null && player.gameObject.activeInHierarchy;
        
        GUILayout.Label($"Player组件存在: {player != null}");
        GUILayout.Label($"Player组件激活: {(player != null ? player.gameObject.activeInHierarchy : false)}");
        GUILayout.Label($"游戏已开始: {isGameStarted}");
        GUILayout.Label($"Board3DController存在: {boardController != null}");
        
        if (boardController != null)
        {
            GUILayout.Label($"BoardUnit数量: {boardController.boardUnits.Count}");
        }
        
        GUILayout.Label("按 G 键查看详细状态");
        GUILayout.Label("游戏开始前：鼠标悬停无高亮");
        GUILayout.Label("游戏开始后：鼠标悬停有高亮");
        GUILayout.EndArea();
    }
} 