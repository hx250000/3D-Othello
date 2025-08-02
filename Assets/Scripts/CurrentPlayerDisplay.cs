using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CurrentPlayerDisplay : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI playerText; // 显示当前玩家的文本组件
    public Image backgroundImage; // 背景框组件
    
    [Header("Texts")]
    public string blackTurnText = "Black Turn";
    public string whiteTurnText = "White Turn";
    public string waitingText = "Waiting to Start";
    
    [Header("Background Colors")]
    public Color blackTurnBackgroundColor = new Color(0.7f, 0.7f, 0.7f, 0.8f); // 黑方回合背景色
    public Color whiteTurnBackgroundColor = new Color(0.3f, 0.3f, 0.3f, 0.8f); // 白方回合背景色
    public Color waitingBackgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.8f); // 等待状态背景色
    
    private Player player;
    private RectTransform rectTransform;
        
    void Awake()
    {
        Debug.Log("CurrentPlayerDisplay: Awake() 被调用");
    }
    
    void Start()
    {
        Debug.Log("CurrentPlayerDisplay: Start() 被调用");
        
        // 获取Player组件
        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("CurrentPlayerDisplay: 找不到Player组件！");
            return;
        }
        else
        {
            Debug.Log("CurrentPlayerDisplay: 成功找到Player组件");
        }
        
        // 获取RectTransform组件
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError("CurrentPlayerDisplay: 找不到RectTransform组件！");
            return;
        }
        else
        {
            Debug.Log("CurrentPlayerDisplay: 成功找到RectTransform组件");
        }
        
        // 检查playerText组件
        if (playerText == null)
        {
            Debug.LogError("CurrentPlayerDisplay: Player Text组件未设置！");
            return;
        }
        else
        {
            Debug.Log("CurrentPlayerDisplay: Player Text组件已设置");
        }
        
        // 检查backgroundImage组件
        if (backgroundImage == null)
        {
            Debug.LogWarning("CurrentPlayerDisplay: Background Image组件未设置！");
        }
        else
        {
            Debug.Log("CurrentPlayerDisplay: Background Image组件已设置");
        }
        
        // 初始化显示
        UpdateDisplay();
    }
    
    void Update()
    {
        // 检查脚本和GameObject是否激活
        if (!this.enabled || !this.gameObject.activeInHierarchy)
        {
            Debug.LogWarning("🔍 CurrentPlayerDisplay: 脚本或GameObject未激活！");
            return;
        }
        
        // 实时更新显示
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("🔍 CurrentPlayerDisplay: P键被按下！");
            UpdatePlayerDisplay("Black", "Black Test");
        }
        
        UpdateDisplay();
    }
    
    void UpdateDisplay()
    {
        if (playerText == null)
        {
            Debug.LogError("CurrentPlayerDisplay: playerText为null");
            return;
        }
        
        // 尝试获取Player组件（如果还没有找到）
        if (player == null)
        {
            player = FindObjectOfType<Player>();
            if (player == null)
            {
                // 游戏还没有开始，显示等待状态
                Debug.Log("CurrentPlayerDisplay: 游戏未开始，显示等待状态");
                playerText.text = waitingText;
                playerText.color = Color.gray;
                return;
            }
            else
            {
                Debug.Log("CurrentPlayerDisplay: 成功找到Player组件");
            }
        }
        
        // 检查Player是否激活
        if (!player.gameObject.activeInHierarchy)
        {
            Debug.Log("CurrentPlayerDisplay: Player未激活，显示等待状态");
            playerText.text = waitingText;
            playerText.color = Color.gray;
            return;
        }
        
        Debug.Log("当前玩家回合类型：" + player.currentPieceType);
        
        // 根据当前玩家类型更新文本
        switch (player.currentPieceType)
        {
            case BoardUnit.PieceType.Black:
                Debug.Log("黑方回合");
                playerText.text = blackTurnText;
                playerText.color = Color.black;
                if (backgroundImage != null)
                {
                    backgroundImage.color = blackTurnBackgroundColor;
                }
                break;
                
            case BoardUnit.PieceType.White:
                Debug.Log("白方回合");
                playerText.text = whiteTurnText;
                playerText.color = Color.white;
                if (backgroundImage != null)
                {
                    backgroundImage.color = whiteTurnBackgroundColor;
                }
                break;
                
            default:
                Debug.Log("等待开始");
                playerText.text = waitingText;
                playerText.color = Color.gray;
                if (backgroundImage != null)
                {
                    backgroundImage.color = waitingBackgroundColor;
                }
                break;
        }
    }
    
    void UpdatePlayerDisplay(string color, string text)
    {
        if (playerText == null) 
        {
            Debug.LogError("CurrentPlayerDisplay: playerText为null");
            return;
        }  
        
        playerText.text = text;
        if (color == "White")
        {
            //playerText.text = whiteTurnText;
            playerText.color = Color.white;
            if (backgroundImage != null)
            {
                backgroundImage.color = whiteTurnBackgroundColor;
            }
        }
        else if (color == "Black")
        {
            //playerText.text = blackTurnText;
            playerText.color = Color.black;
            if (backgroundImage != null)
            {
                backgroundImage.color = blackTurnBackgroundColor;
            }
        }
        
        Debug.Log($"🔍 UpdatePlayerDisplay: 设置文本为 '{text}', 颜色为 {color}");
    }
} 
