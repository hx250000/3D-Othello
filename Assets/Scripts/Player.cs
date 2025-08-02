using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;

public class Player : MonoBehaviour
{
    [Tooltip("Enable debug logs for player actions.")]
    public bool DEBUG=true;

    // --- Game State ---
    public int currentStep { get; private set; }
    public BoardUnit.PieceType currentPieceType { get; private set; }

    // --- Component References ---
    public Board3DController board3DController;
    public ReplayBoard replayBoard;
    public AgentController agentController;

    // --- Optimization: Authoritative State & Caching ---
    private Dictionary<Vector3Int, BoardUnit.PieceType> authoritativeBoardState;
    private List<Vector3Int> legalMovesCache;

    private ArtEffects artEffects;

    // === OTHELLO MODIFIED START ===
    // 围棋的劫相关变量不再需要
    // private int? koStateHash;
    // === OTHELLO MODIFIED END ===

    //高亮显示新增
    private Vector3Int? lastHoveredPosition = null;
    private bool wasCtrlPressed = false; // 跟踪Ctrl键的上一帧状态


    // --- Unity Lifecycle Methods ---

    void Start()
    {
        artEffects = GetComponent<ArtEffects>();
        ResetPlayer();
    }

    /// <summary>
    /// This is the lean, correct Update method. It only handles routing to input processing.
    /// </summary>
    void Update()
    {
        // Only process human input if it's not an AI's turn
        if (agentController != null && !agentController.IsTurnOfAgent())
        {
            HandleHumanInput();
        }
    }

    // --- Public Game Flow Methods ---

    /// <summary>
    /// Resets the entire game state to the beginning.
    /// </summary>
    public void ResetPlayer()
    {
        currentStep = 0;
        
        authoritativeBoardState = new Dictionary<Vector3Int, BoardUnit.PieceType>();
        if (board3DController.boardUnits != null)
        {
            // 初始化棋盘状态，将所有棋子设置为空
            foreach (var unit in board3DController.boardUnits)
            {
                authoritativeBoardState[unit.Position] = BoardUnit.PieceType.None;
            }
        }
        
        board3DController.ResetBoard();
        board3DController.SetInitialOthelloPieces(authoritativeBoardState);

        // === 新增：清除所有高亮 ===
        board3DController.ClearAllHighlights();

        replayBoard?.SendCurrentBoardUnits(ConvertBoardStateToReplayList());

        // === OTHELLO MODIFIED START ===
        // koStateHash = null; // 不再需要
        // === OTHELLO MODIFIED END ===

        UpdateLegalMovesCache();
    }

    public void AdvanceTurnForPass()
    {
        currentStep++;
        // === 新增：跳过回合后更新可落子点高亮 ===
        UpdateLegalMovesCache();
    }

    /// <summary>
    /// Updates the cache of all legal moves for the current player.
    /// This is the core of the performance optimization.
    /// </summary>
    public void UpdateLegalMovesCache()
    {
        if (legalMovesCache == null)
        {
            legalMovesCache = new List<Vector3Int>();
        }
        legalMovesCache.Clear();

        currentPieceType = (currentStep % 2 == 0) ? BoardUnit.PieceType.Black : BoardUnit.PieceType.White;
        
        // 添加调试信息
        Debug.Log($"UpdateLegalMovesCache - Step: {currentStep}, CurrentPieceType: {currentPieceType}");

        if (authoritativeBoardState == null) return;

        foreach (var pos in authoritativeBoardState.Keys)
        {
            if (authoritativeBoardState[pos] == BoardUnit.PieceType.None)
            {
                if (IsMoveLegal(pos))
                {
                    legalMovesCache.Add(pos);
                }
            }
        }

        // === 新增：更新可落子点高亮显示 ===
        if (board3DController != null)
        {
            //board3DController.HighlightLegalMoves(legalMovesCache);
            if (DEBUG) Debug.Log($"🟢 已高亮显示 {legalMovesCache.Count} 个可落子点");
        }
    }

    /// <summary>
    /// Places a piece on the board, updates all states, and returns captured pieces.
    /// </summary>
    /// <returns>A list of BoardUnit objects that were captured.</returns>
    public List<BoardUnit> PlacePiece(BoardUnit unit)
    {
        // === OTHELLO MODIFIED START ===
        // koStateHash = null; // 不再需要
        // authoritativeBoardState[unit.Position] = currentPieceType;
        // board3DController.ChangeBoardUnits(new List<BoardUnit> { unit }, currentPieceType);
        // var deadPieces = CalculateCapturesAfterMove(unit.Position);
        // if (deadPieces.Count > 0) { ... }
        // board3DController.ChangeBoardUnits(deadPieces, BoardUnit.PieceType.None);
        // ...
        // return deadPieces;
        // --- 黑白棋逻辑 ---
        var flippedUnits = new List<BoardUnit>();
        var toFlip = FindFlippablePieces(unit.Position, currentPieceType, authoritativeBoardState);
        if (toFlip.Count > 0)
        {
            authoritativeBoardState[unit.Position] = currentPieceType;
            board3DController.ChangeBoardUnits(new List<BoardUnit> { unit }, currentPieceType);
            flippedUnits.Add(unit);
            
            Debug.Log($"{currentPieceType} 落子于 {unit.Position}");
            
            foreach (var pos in toFlip)
            {
                authoritativeBoardState[pos] = currentPieceType;
                var flipUnit = board3DController.boardUnits.FirstOrDefault(bu => bu.Position == pos);
                if (flipUnit != null)
                {
                    flipUnit.SetPieceType(currentPieceType);
                    flippedUnits.Add(flipUnit);
                }
            }
            artEffects?.SoundEffect("place");
        }
        else
        {
            Debug.Log($"落子失败 - 位置: {unit.Position}");
        }
        
        currentStep++;
        
        // === 新增：落子后清除高亮，然后重新显示新的可落子点 ===
        board3DController?.ClearAllHighlights();
        
        replayBoard?.SendCurrentBoardUnits(ConvertBoardStateToReplayList());
        UpdateLegalMovesCache();
        return flippedUnits;
        // === OTHELLO MODIFIED END ===
    }

    /// <summary>
    /// Reverts the game to the previous step (Undo).
    /// </summary>
    public void HuiQi()
    {
        if (currentStep <= 0)
        {
            Debug.Log("Cannot undo, at the beginning of the game.");
            return;
        }

        // FIX for CS1503: Convert the List<SimpleBoardUnit> from ReplayBoard into the Dictionary we need.
        List<SimpleBoardUnit> previousStateList = replayBoard.GetReplayBoardUnits(currentStep - 1);
        if(previousStateList == null || previousStateList.Count == 0)
        {
             Debug.LogError("HuiQi Error: ReplayBoard returned an invalid state. Cannot revert.");
             return;
        }

        replayBoard.DeleteStep();
        currentStep--;

        // Perform the conversion
        authoritativeBoardState = new Dictionary<Vector3Int, BoardUnit.PieceType>();
        foreach(var simpleUnit in previousStateList)
        {
            authoritativeBoardState[simpleUnit.Position] = simpleUnit.PieceType;
        }

        foreach (var kvp in authoritativeBoardState)
        {
            var unit = board3DController.boardUnits.FirstOrDefault(u => u.Position == kvp.Key);
            if (unit != null)
            {
                unit.SetPieceType(kvp.Value);
            }
        }
        
        // === 新增：悔棋后清除高亮，然后重新显示新的可落子点 ===
        board3DController?.ClearAllHighlights();
        
        UpdateLegalMovesCache();
        Debug.Log($"Reverted to step {currentStep}.");
    }

    // --- Public "Getter" Methods (High-Efficiency Checks) ---
    
    public bool CanPlace(BoardUnit unit)
    {
        //Debug.Log($"CanPlace: {unit.Position} LegalMovesCache: {legalMovesCache.Count}");
        return legalMovesCache != null && legalMovesCache.Contains(unit.Position);
    }
    
    public bool IsEnd()
    {
        
        return legalMovesCache != null && legalMovesCache.Count == 0;
    }

    // === 新增：获取可落子点数量（用于测试） ===
    public int GetLegalMovesCount()
    {
        return legalMovesCache != null ? legalMovesCache.Count : 0;
    }

    // === 新增：获取可落子点列表（用于测试） ===
    public List<Vector3Int> GetLegalMoves()
    {
        return legalMovesCache != null ? new List<Vector3Int>(legalMovesCache) : new List<Vector3Int>();
    }

    // --- Private Core Logic Methods ---

    private void HandleHumanInput()//增加了悬停高亮
    {
        // Right-click to show the full board
        if (Input.GetMouseButtonDown(1)) { board3DController.Show(); }
        // Middle-click to scatter/assemble the board
        else if (Input.GetMouseButtonDown(2)) { board3DController.Scatter(); }

        // 检测Ctrl键状态变化
        bool isCtrlPressed = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        
        // 如果Ctrl键从按下变为松开，恢复棋盘显示并清除可视化平面
        if (wasCtrlPressed && !isCtrlPressed)
        {
            board3DController.Show(true); // 恢复显示整个棋盘
            board3DController.ClearVisualPlane(); // 清除可视化平面
            Debug.Log("Ctrl键松开，恢复棋盘显示");
        }
        
        // 更新Ctrl键状态
        wasCtrlPressed = isCtrlPressed;

        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit) && hit.collider.TryGetComponent<BoardUnit>(out var boardUnit))
        {
            Vector3Int hoverPos = boardUnit.Position;

            // 如果按住Ctrl键，显示截面
            if (isCtrlPressed)
            {
                board3DController.ShowPlaneAt(hoverPos);
            }

            if (DEBUG) { 
                //Debug.Log("Hovering over Pos: " + hoverPos.ToString()); 
            }

            if (Input.GetMouseButtonDown(0)) // Left-click
            {
                if (!isCtrlPressed) // 只有在没有按住Ctrl键时才允许落子
                {
                    bool placeable = CanPlace(boardUnit);
                    //Debug.Log($"placeable: {placeable}");
                    if (placeable)
                    {
                        // 保存落子前的玩家类型
                        var actingPlayerColor = currentPieceType;
                        var capturedPieces = PlacePiece(boardUnit);
                        agentController.EndTurn(capturedPieces.Count, actingPlayerColor);
                    }
                    else
                    {
                        if (DEBUG) Debug.Log($"Invalid move at {hoverPos}.");
                    }
                }
            }
        }
        else
        {
            // 鼠标未悬停在棋盘上，清除普通高亮（保留可落子点高亮）
            if (lastHoveredPosition.HasValue)
            {
                board3DController.ClearHighlight();
                lastHoveredPosition = null;
            }
            
            // 如果鼠标离开棋盘但Ctrl键仍然按住，保持截面显示
            // 如果Ctrl键松开，恢复棋盘显示并清除可视化平面
            if (!isCtrlPressed)
            {
                board3DController.Show(true);
                board3DController.ClearVisualPlane(); // 清除可视化平面
            }
        }
    }

    
    private bool IsMoveLegal(Vector3Int movePos)
    {
        // === OTHELLO MODIFIED START ===
        // 黑白棋合法性：落子后能翻转对方棋子
        if (authoritativeBoardState[movePos] != BoardUnit.PieceType.None)
            return false;
        var toFlip = FindFlippablePieces(movePos, currentPieceType, authoritativeBoardState);
        return toFlip.Count > 0;
        // === OTHELLO MODIFIED END ===
    }

    // === OTHELLO MODIFIED START ===
    // 新增：查找所有可翻转的棋子
    private List<Vector3Int> FindFlippablePieces(Vector3Int movePos, BoardUnit.PieceType playerColor, Dictionary<Vector3Int, BoardUnit.PieceType> board)
    {
        var directions = GetAllDirections3D();
        var opponentColor = (playerColor == BoardUnit.PieceType.Black) ? BoardUnit.PieceType.White : BoardUnit.PieceType.Black;
        var flippable = new List<Vector3Int>();
        foreach (var dir in directions)
        {
            var temp = new List<Vector3Int>();
            var pos = movePos + dir;
            while (board.ContainsKey(pos) && board[pos] == opponentColor)
            {
                temp.Add(pos);
                pos += dir;
            }
            if (temp.Count > 0 && board.ContainsKey(pos) && board[pos] == playerColor)
            {
                flippable.AddRange(temp);
            }
        }
        return flippable;
    }
    // 新增：获取3D所有26个方向
    private List<Vector3Int> GetAllDirections3D()
    {
        var dirs = new List<Vector3Int>();
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
                for (int dz = -1; dz <= 1; dz++)
                    if (!(dx == 0 && dy == 0 && dz == 0))
                        dirs.Add(new Vector3Int(dx, dy, dz));
        return dirs;
    }
    // === OTHELLO MODIFIED END ===

    private List<SimpleBoardUnit> ConvertBoardStateToReplayList()
    {
        var replayList = new List<SimpleBoardUnit>();
        foreach (var kvp in authoritativeBoardState)
        {
            // We use the constructor revealed by the error message.
            // Since we no longer track EyeType for performance, we pass a default value.
            replayList.Add(new SimpleBoardUnit(kvp.Value, BoardUnit.EyeType.None, kvp.Key));
        }
        return replayList;
    }

    private IEnumerable<Vector3Int> GetNeighbors(Vector3Int pos)
    {
        yield return pos + Vector3Int.right;
        yield return pos + Vector3Int.left;
        yield return pos + Vector3Int.up;
        yield return pos + Vector3Int.down;
        yield return pos + new Vector3Int(0, 0, 1);
        yield return pos + new Vector3Int(0, 0, -1);
    }
    // === OTHELLO MODIFIED START ===
    // 以下围棋相关函数可删除：
    // private List<BoardUnit> CalculateCapturesAfterMove(Vector3Int movePos)
    // private List<Vector3Int> CheckCaptures(...)
    // private bool CheckLibertyForGroup(...)
    // public List<Vector3Int> GetGroup(...)
    // private int GetBoardStateHash(...)
    // === OTHELLO MODIFIED END ===
}