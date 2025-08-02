using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Unity.VisualScripting;
public class Board3DController : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject boardcellPrefab; // 棋盘单元预制体
    // public GameObject styleNormal;
    // public GameObject styleUAV1;
    // public GameObject styleUAV2;
    public ArtEffects artEffects;

    public int pieceStyle = 0;
    public int boardSize = 5; // 棋盘大小
    public float spacing = 1.0f; // 棋盘单元间隔
    public bool scattered = true;
    public Vector3 centerPosition;
    public float idleRotationSpeed = 20.0f;//待机旋转速度

    public Toggle toggleX;
    public Toggle toggleY;
    public Toggle toggleZ;
    public Toggle toggleOneSide;

    public float scatteredSpace = 2.5f;
    public float targetSpacing = 2.5f; // 目标间距值
    public float duration = 0.5f; // 动画持续时间

    private float startSpacing = 1.0f; // 初始间距值
    private float elapsedTime; // 已经过的时间

    public AudioSource asembleAudio;
    public AudioSource scatterAudio;
    // 记录当前棋盘状态
    public List<BoardUnit> boardUnits = new List<BoardUnit>();

    // === 新增区域：高亮支持 ===
    public Material highlightMaterial;
    public Material normalMaterial;
    private List<BoardUnit> highlightedUnits = new List<BoardUnit>();

    public GameObject visualPlanePrefab; // 拖入 VisualPlane.prefab
    private GameObject activePlaneInstance;


    // ===========================

    private void Awake()
    {
        // 在生成棋盘前，做一个最终的安全检查
        if (boardcellPrefab == null)
        {
            Debug.LogError("FATAL: Boardcell Prefab is not assigned in the Board3DController Inspector!", this.gameObject);
            // 禁用自身，防止进一步的崩溃
            this.enabled = false;
            return;
        }
        GenerateBoard();
    }
    void Start()
    {
        scattered = true; 
        Rearrange(scatteredSpace);
        
        GetCenterPosition();
        // Idle();
        //Debug.Log(boardUnits.Count);
    }

    //生成棋盘
    void GenerateBoard()
    {
        for (int x = 0; x < boardSize; x++) 
        {
            for (int y = 0; y < boardSize; y++) 
            {
                for (int z = 0; z < boardSize; z++) 
                {
                    Vector3 position = new Vector3(x * spacing, y * spacing, z * spacing);
                    // 确保这里实例化的就是那个唯一的、正确的预制件
                    GameObject boardCell = Instantiate(boardcellPrefab, position, Quaternion.identity);
                    
                    // === 新增：确保BoardUnit组件存在 ===
                    BoardUnit boardUnit = boardCell.GetComponent<BoardUnit>();
                    if (boardUnit == null)
                    {
                        boardUnit = boardCell.AddComponent<BoardUnit>();
                        Debug.Log($"🟡 为棋盘单元 {x},{y},{z} 添加了BoardUnit组件");
                    }
                    // =====================================
                    
                    boardUnit.Position = new Vector3Int(x, y, z);
                    boardUnits.Add(boardUnit);
                    boardCell.transform.SetParent(gameObject.transform);
                }
            }
        }
    }

    public void RegenerateBoard() {
        foreach (Transform child in transform)
        {
            // 销毁子物体
            Destroy(child.gameObject);
        }
        boardUnits.Clear();
        GenerateBoard();
        ResetBoard();
        GetCenterPosition();
        
        //SetInitialOthelloPieces();
        
    }
    // boardUnits的一些公用函数
    /* ---------------------------------------------------------------------------------------------------*/
    // 获取boardUnits列表
    public List<BoardUnit> GetCurrentBoardUnitList()
    {
        return new List<BoardUnit>(boardUnits);
        //return boardUnits;
    }

    // 将需要更改的棋子以列表的形式传给boardUnits,通过查找相同的下标进行更换
    public void ChangeBoardUnits(List<BoardUnit> changeUnits, BoardUnit.PieceType type)
    {
        foreach(var changeUnit in changeUnits)
        {
            // 查找boardUnits中具有相同Location的BoardUnit
            int index = boardUnits.FindIndex(unit => unit.Position == changeUnit.Position);
            if (index != -1)
            {
                
                // 替换找到的BoardUnit的类型
                boardUnits[index].CurrentPieceType = type;
                // === OTHELLO MODIFIED START ===
                boardUnits[index].SetPieceType(type); // 确保视觉同步
                // === OTHELLO MODIFIED END ===
            }
        }
    }

    //重置棋盘
    public void ResetBoard()
    {
        foreach (var boardUnit in boardUnits)
        {
            boardUnit.CurrentPieceType = BoardUnit.PieceType.None;
            boardUnit.SetPieceType(BoardUnit.PieceType.None);
        }
        // === OTHELLO MODIFIED START ===
        //SetInitialOthelloPieces();
        // === OTHELLO MODIFIED END ===
    }


    //显示平面
    public void ShowPlaneAt(Vector3 position)
    {
        this.Show(false);
        if (toggleX.isOn)
        {
            foreach (var boardUnit in boardUnits)
            {
                if (boardUnit.Position.x == position.x)
                {
                    boardUnit.gameObject.SetActive(true);
                }
            }
            Debug.Log("x is on");
        }
        if (toggleY.isOn)
        {
            foreach (var boardUnit in boardUnits)
            {
                if (boardUnit.Position.y == position.y)
                {
                    boardUnit.gameObject.SetActive(true);
                }
            }
            Debug.Log("y is on");
        }
        if (toggleZ.isOn)
        {
            foreach (var boardUnit in boardUnits)
            {
                if (boardUnit.Position.z == position.z)
                {
                    boardUnit.gameObject.SetActive(true);
                }
            }
            Debug.Log("z is on");
        }
        if (toggleOneSide.isOn)
        {
            BoardUnit.PieceType type = BoardUnit.PieceType.None;
            foreach (var boardUnit in boardUnits)
            {
                if (boardUnit.Position == position)
                {
                    type = boardUnit.CurrentPieceType;
                }
            }
            
            foreach (var boardUnit in boardUnits)
            {
                if (boardUnit.CurrentPieceType == type)
                {
                    boardUnit.gameObject.SetActive(true);
                }
            }

            Debug.Log("toggleOneSide is on");
        }
    }
    //显示整个棋盘
    public void Show(bool active = true)
    {
        foreach (var boardUnit in boardUnits)
        {
            boardUnit.gameObject.SetActive(active);
        }
    }

    //获取棋盘中心点位置
    public Vector3 GetCenterPosition()
    {
        float radius = (boardSize - 1) * spacing / 2.0f;
        centerPosition = new Vector3(radius,radius,radius);
        return centerPosition;
    }

    //棋盘待机状态
    public void Idle(bool active = true)
    {
        if (active)
        {
            StartCoroutine("IdleRotation");
        }
        else
        {
            StopCoroutine("IdleRotation");
            Debug.Log("stop idle");
        }
    }

    IEnumerator IdleRotation()
    {
        while (true)
        {
            //Vector3 worldCenterPosition = transform.TransformPoint(GetCenterPosition());

            //Debug.Log("centerposition:" + centerPosition.ToString());
            // 围绕局部中心点的Y轴旋转棋盘
            transform.RotateAround(GetCenterPosition(), Vector3.up, idleRotationSpeed * Time.deltaTime);
            foreach (var boardUnit in boardUnits)
            {
                //boardUnit.transform.rotation = Quaternion.LookRotation(transform.parent.forward);
                boardUnit.transform.rotation = Quaternion.LookRotation(boardUnit.transform.parent.up);
            }
            // 等待直到下一帧
            yield return null;
        }
    }

    public void Scatter()
    {
        if (scattered)
        {
            startSpacing = scatteredSpace;
            targetSpacing = 1.0f;
            duration = 0.5f;
            scattered = false;
            //asembleAudio.Play();
        }
        else{
            startSpacing = 1.0f;
            targetSpacing = scatteredSpace;
            duration = 0.5f;
            scattered= true;
            scatterAudio.Play();
        }
        StartCoroutine(AnimateSpacing());
    }



    // === 新增：高亮落子点所在局部平面 ===
    public void HighlightRegion(Vector3Int pos, int range = 1)
    {
        ClearHighlight();
        Debug.Log($"🟦 高亮显示 {pos} 所在的平面");

        foreach (var unit in boardUnits)
        {
            Vector3Int p = unit.Position;

            if ((toggleX.isOn && p.x == pos.x) ||
                (toggleY.isOn && p.y == pos.y) ||
                (toggleZ.isOn && p.z == pos.z))
            {
                Renderer r = unit.GetComponent<Renderer>();
                if (r && highlightMaterial != null)
                {
                    r.material = highlightMaterial;
                    highlightedUnits.Add(unit);
                }
            }
        }
    }

    // === 新增：高亮单个棋子 ===
    public void HighlightSingleUnit(Vector3Int pos)
    {
        ClearHighlight();
        Debug.Log($"🟦 高亮显示单个棋子：{pos}");

        var unit = boardUnits.Find(u => u.Position == pos);
        if (unit != null)
        {
            Renderer r = unit.GetComponent<Renderer>();
            if (r && highlightMaterial != null)
            {
                r.material = highlightMaterial;
                highlightedUnits.Add(unit);
            }
        }
    }
    // ========================

    public void ClearHighlight()
    {
        Debug.Log("Clearing all highlights");
        foreach (var unit in highlightedUnits)
        {
            Renderer r = unit.GetComponent<Renderer>();
            if (r && normalMaterial != null)
            {
                r.material = normalMaterial;
            }
        }
        highlightedUnits.Clear();
    }

    public void ClearAllHighlights()
    {
        ClearHighlight();
    }
    
    /// <summary>
    /// 在指定坐标显示 XY / YZ / XZ 平面
    /// </summary>
    public void ShowVisualPlaneAt(Vector3Int pos)
    {
        if (visualPlanePrefab == null)
        {
            Debug.LogWarning("visualPlanePrefab not assigned.");
            return;
        }

        // 清除已有平面
        if (activePlaneInstance != null)
        {
            Destroy(activePlaneInstance);
        }

        // 如果没有选中任何按钮，不显示平面
        if (!toggleX.isOn && !toggleY.isOn && !toggleZ.isOn)
        {
            return;
        }

        // 创建新的平面实例
        activePlaneInstance = Instantiate(visualPlanePrefab);

        // 确定显示的方向 - 优先显示X，然后是Y，最后是Z
        if (toggleX.isOn)
        {
            // YZ平面，固定X
            activePlaneInstance.transform.position = new Vector3(pos.x * spacing, centerPosition.y, centerPosition.z);
            activePlaneInstance.transform.rotation = Quaternion.Euler(0, 90, 0); // YZ 平面朝向
            activePlaneInstance.transform.localScale = new Vector3(boardSize * spacing, 1f, boardSize * spacing);
        }
        else if (toggleY.isOn)
        {
            // XZ平面，固定Y
            activePlaneInstance.transform.position = new Vector3(centerPosition.x, pos.y * spacing, centerPosition.z);
            activePlaneInstance.transform.rotation = Quaternion.Euler(90, 0, 0); // XZ 平面朝向
            activePlaneInstance.transform.localScale = new Vector3(boardSize * spacing, 1f, boardSize * spacing);
        }
        else if (toggleZ.isOn)
        {
            // XY平面，固定Z
            activePlaneInstance.transform.position = new Vector3(centerPosition.x, centerPosition.y, pos.z * spacing);
            activePlaneInstance.transform.rotation = Quaternion.identity; // 默认 XY 朝向
            activePlaneInstance.transform.localScale = new Vector3(boardSize * spacing, 1f, boardSize * spacing);
        }
    }

    /// <summary>
    /// 清除可视化平面
    /// </summary>
    public void ClearVisualPlane()
    {
        if (activePlaneInstance != null)
        {
            Destroy(activePlaneInstance);
            activePlaneInstance = null;
        }
    }

    // ===========================

    // === OTHELLO MODIFIED START ===
    // 新增：设置3D黑白棋中心4格对角布局
    public void SetInitialOthelloPieces(Dictionary<Vector3Int, BoardUnit.PieceType> boardState)
    {
        if (boardSize < 3) return; // 棋盘太小不处理
        int c = boardSize / 2;
        int cLow = (boardSize % 2 == 0) ? c - 1 : c;
        // 以奇数阶为例，中心点为(c,c,c)
        // 4格对角布局
        var initPositions = new List<(Vector3Int pos, BoardUnit.PieceType type)>
        {
            (new Vector3Int(c, c, c), BoardUnit.PieceType.Black),
            (new Vector3Int(c, c, c+1), BoardUnit.PieceType.White),
            (new Vector3Int(c, c+1, c), BoardUnit.PieceType.White),
            (new Vector3Int(c, c+1, c+1), BoardUnit.PieceType.Black),
            (new Vector3Int(c+1, c, c), BoardUnit.PieceType.White),
            (new Vector3Int(c+1, c, c+1), BoardUnit.PieceType.Black),
            (new Vector3Int(c+1, c+1, c), BoardUnit.PieceType.Black),
            (new Vector3Int(c+1, c+1, c+1), BoardUnit.PieceType.White)
        };
        
        Debug.Log($"设置初始棋子 - 棋盘大小: {boardSize}, 中心点: {c}");
        
        foreach (var (pos, type) in initPositions)
        {
            var unit = boardUnits.Find(u => u.Position == pos);
            if (unit != null)
            {
                unit.CurrentPieceType = type;
                unit.SetPieceType(type);
                if (boardState != null)
                {
                    boardState[pos] = type;
                }
                Debug.Log($"设置棋子位置 {pos} 为 {type}");
            }
            else
            {
                Debug.LogWarning($"未找到位置 {pos} 的棋盘单元");
            }
        }
    }
    // === OTHELLO MODIFIED END ===


    IEnumerator AnimateSpacing()
    {
        elapsedTime = 0;
        while (elapsedTime < duration)
        {
            // 更新spacing值
            float t = elapsedTime / duration;
            // 使用插值计算当前spacing值
            float currentSpacing = Mathf.LerpUnclamped(startSpacing, targetSpacing, t*t);
            // 更新你的对象以反映新的spacing值
            //UpdateSpacing(currentSpacing);
            Rearrange(currentSpacing);
            GetCenterPosition();
            

            // 等待下一帧
            yield return null;
            // 更新已过时间
            elapsedTime += Time.deltaTime;
        }

        // 确保最终达到目标值
        //UpdateSpacing(targetSpacing);
        Rearrange(targetSpacing);
        GetCenterPosition();
        
    }
    //打散/合并棋盘
    public void Rearrange(float spacing)
    {
        this.spacing = spacing;
        foreach (var boardUnit in boardUnits)
        {
            Vector3 position = new Vector3(boardUnit.Position.x * spacing, boardUnit.Position.y * spacing, boardUnit.Position.z * spacing);
            boardUnit.gameObject.transform.position = position;
        }
    }
}

