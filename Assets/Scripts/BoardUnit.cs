
using UnityEngine;
using System.Collections.Generic;

public class BoardUnit : MonoBehaviour
{
    // 单元格
    public GameObject boardCell;

    // 棋子的材质
    public Material blackMaterial;
    public Material whiteMaterial;
    public Material defaultMaterial;
    
    // === 新增：高亮材质 ===
    public Material hoverHighlightMaterial; // 鼠标悬停高亮材质
    private Dictionary<Renderer, Material> originalMaterials = new Dictionary<Renderer, Material>(); // 保存每个Renderer的原始材质
    private bool isHovered = false; // 是否正在悬停
    private bool isHighlighted = false; // 是否正在被外部高亮
    private Board3DController boardController; // 引用Board3DController
    private Player player; // 引用Player组件来判断游戏是否开始
    // =====================

    // 三维位置
    public Vector3Int Position { get; set; }
    // 透明度
    [Range(0.0f, 1.0f)]
    public float Transparency;
    // 棋子种类枚举
    public enum PieceType
    {
        None,
        Black,
        White
    }

    // 当前棋子种类
    public PieceType CurrentPieceType { get; set; }

    //眼的类型，黑白真眼、假眼
    public enum EyeType
    {
        None,
        Black,
        White
    }

    public EyeType CurrentEyeType { get; set; }
    
    // === 新增：鼠标事件组件 ===
    private Collider unitCollider;
    // ========================
    
    // 在Start方法中初始化位置和透明度
    void Start()
    {
        // 初始化棋子种类为无
        CurrentPieceType = PieceType.None;
        // 初始化眼种类为无
        CurrentEyeType = EyeType.None;
        SetOpacity(0.2f);
        
        // === 新增：初始化鼠标交互 ===
        unitCollider = GetComponent<Collider>();
        if (unitCollider == null)
        {
            // 如果没有Collider，添加一个BoxCollider
            unitCollider = gameObject.AddComponent<BoxCollider>();
        }
        
        // 获取Board3DController引用
        boardController = FindObjectOfType<Board3DController>();
        // 获取Player引用来判断游戏是否开始
        player = FindObjectOfType<Player>();
        // ===========================
    }

    void Update()
    {
        
         SetPieceType(CurrentPieceType);
    }

    // === 新增：检查游戏是否已开始 ===
    private bool IsGameStarted()
    {
        // 检查Player组件是否存在且激活
        return player != null && player.gameObject.activeInHierarchy;
    }
    // ===============================

    // === 新增：鼠标悬停事件处理 ===
    void OnMouseEnter()
    {
        if (!isHovered)
        {
            isHovered = true;
            ApplyHoverHighlight();
        }
    }

    void OnMouseExit()
    {
        if (isHovered)
        {
            isHovered = false;
            RemoveHoverHighlight();
        }
    }
    
    // 应用悬停高亮
    private void ApplyHoverHighlight()
    {
        // 优先使用设置的高亮材质，如果没有则使用Board3DController的highlightMaterial
        Material highlightMat = hoverHighlightMaterial;
        if (highlightMat == null && boardController != null)
        {
            highlightMat = boardController.highlightMaterial;
        }
        
        if (highlightMat == null) return;
        
        // 获取所有Renderer组件
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            // 保存原始材质（如果还没有保存）
            if (!originalMaterials.ContainsKey(renderer))
            {
                originalMaterials[renderer] = renderer.material;
            }
            
            // 应用高亮材质
            renderer.material = highlightMat;
        }
    }

    // 移除悬停高亮
    private void RemoveHoverHighlight()
    {
        if (originalMaterials.Count == 0) return;
        
        // 获取所有Renderer组件
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        foreach (Renderer renderer in renderers)
        {
            // 恢复原始材质
            if (originalMaterials.ContainsKey(renderer))
            {
                renderer.material = originalMaterials[renderer];
            }
        }
        
        // 清除原始材质引用，以便下次重新保存
        originalMaterials.Clear();
    }
    
    // 强制清除高亮状态（用于外部调用）
    public void ClearHoverHighlight()
    {
        if (isHovered)
        {
            isHovered = false;
            RemoveHoverHighlight();
        }
    }
    
    // === 新增：外部高亮控制 ===
    /*
    /// <summary>
    /// 设置外部高亮状态
    /// </summary>
    public void SetExternalHighlight(Material highlightMaterial)
    {
        isHighlighted = true;
        Renderer r = GetComponent<Renderer>();
        if (r != null && highlightMaterial != null)
        {
            r.material = highlightMaterial;
        }
    }
    
    /// <summary>
    /// 清除外部高亮状态
    /// </summary>
    public void ClearExternalHighlight(Material normalMaterial)
    {
        isHighlighted = false;
        Renderer r = GetComponent<Renderer>();
        if (r != null && normalMaterial != null)
        {
            r.material = normalMaterial;
        }
    }
    */
    // ============================

    public void SetOpacity(float newOpacity)
    {
        // 获取预制体上的所有Renderer组件
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        // 遍历所有Renderer组件
        foreach (Renderer renderer in renderers)
        {
            // 获取并修改材质的颜色属性
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                Color color = materials[i].color;
                color.a = newOpacity; // 设置新的透明度值
                materials[i].color = color;
            }
        }
    }

    // 设置棋子种类的公共方法
    public void SetPieceType(PieceType type)
    {
        CurrentPieceType = type;
        if(type != PieceType.None)
        {
            Debug.Log($"SetPieceType 被调用 - 位置: {Position}, 类型: {type}");
        }
        
        // 确保boardCell已经实例化
        if (boardCell != null)
        {
            // 尝试查找UAV piece
            Transform pieceWhiteTransform = boardCell.transform.Find("白色无人机");
            Transform pieceBlackTransform = boardCell.transform.Find("黑色无人机");

            if (pieceWhiteTransform != null && pieceBlackTransform != null)
            {
                Renderer rendererWhite = pieceWhiteTransform.GetComponent<Renderer>();
                Renderer rendererBlack = pieceBlackTransform.GetComponent<Renderer>();

                if (rendererWhite != null && rendererBlack != null)
                {
                    Material materialWhite = defaultMaterial;
                    Material materialBlack = defaultMaterial;
                    switch (type)
                    {
                        case PieceType.Black:
                            pieceWhiteTransform.gameObject.SetActive(false);
                            pieceBlackTransform.gameObject.SetActive(true);
                            break;
                        case PieceType.White:
                            pieceWhiteTransform.gameObject.SetActive(true);
                            pieceBlackTransform.gameObject.SetActive(false);
                            break;
                        case PieceType.None:
                            pieceWhiteTransform.gameObject.SetActive(false);
                            pieceBlackTransform.gameObject.SetActive(false);
                            break;
                    }
                    rendererWhite.material = materialWhite;
                    rendererBlack.material = materialBlack;
                }
                else
                {
                    Debug.LogError("Renderer component not found on the UAV piece.");
                }
            }
            else
            {
                // 如果找不到UAV piece，则使用普通piece的代码
                Transform pieceTransform = boardCell.transform.Find("Piece");
                if (pieceTransform != null)
                {
                    Renderer renderer = pieceTransform.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        Material materials = defaultMaterial;
                        switch (type)
                        {
                            case PieceType.Black:
                                materials = blackMaterial;
                                break;
                            case PieceType.White:
                                materials = whiteMaterial;
                                break;
                            case PieceType.None:
                                // 默认材质已经赋值，无需更改
                                break;
                        }
                        renderer.material = materials;
                    }
                    else
                    {
                        Debug.LogError("Renderer component not found on the piece.");
                    }
                }
                else
                {
                    Debug.LogError("Piece or UAV piece not found in boardCell.");
                }
            }
        }
        else
        {
            Debug.LogError("boardCell prefab is not instantiated.");
        }


    }
}



