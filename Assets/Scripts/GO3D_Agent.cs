using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System.Linq;
using Unity.MLAgents.SideChannels; // 引入SideChannels

public class GO3D_Agent : Agent
{
    // --- 新增：Side Channel 用于接收价值评估 ---
    public ValueSideChannel valueSideChannel;
    public float LastReceivedValue { get; private set; }
    public bool isMainAgent = false;

    // (保留您原来的所有变量)
    public Player player;
    public Board3DController board;
    public AgentController agentController;
    public BoardUnit.PieceType pieceType;

    private int illegalMoveAttempts = 0;
    private const int MAX_ILLEGAL_ATTEMPTS = 15;

    public void SetValueChannel(ValueSideChannel channel)
    {
        this.valueSideChannel = channel;
        // 确保先移除旧的监听，再添加新的，防止重复订阅
        this.valueSideChannel.OnValueReceived -= OnValueReceivedHandler;
        this.valueSideChannel.OnValueReceived += OnValueReceivedHandler;
    }

    private void OnValueReceivedHandler(float value)
    {
        // 这里可以加一个判断，确保价值是给自己的（如果未来需要更复杂的逻辑）
        LastReceivedValue = value;
    }
    
    // --- Awake 用于创建和注册Side Channel ---
    public override void Initialize()
    {
        base.Initialize();
    }

    public void OnDestroy()
    {
        if (this.valueSideChannel != null)
        {
            this.valueSideChannel.OnValueReceived -= OnValueReceivedHandler;
        }
    }

    public override void OnEpisodeBegin()
    {
        illegalMoveAttempts = 0;
        LastReceivedValue = 0f; // 重置价值
        
        // （保留您原来的主Agent重置逻辑）
        bool isMainAgent = true; // 您需要一种方式来判断谁是主Agent
        if (isMainAgent)
        {
            if (agentController != null && agentController.gameover != null && agentController.gameover.isTrainingMode)
            {
                agentController.ResetGameEnvironment();
            }
            else
            {
                Debug.Log("对战模式下，不自动重置环境。");
            }
        }
    }



    public override void CollectObservations(VectorSensor sensor)
    {
        // (您的观察逻辑保持不变，它已经很好了)
        float[,,] boardState = new float[board.boardSize, board.boardSize, board.boardSize];
        foreach (var unit in board.boardUnits)
        {
            float value = 0f;
            if (unit.CurrentPieceType == BoardUnit.PieceType.Black) value = 1.0f;
            else if (unit.CurrentPieceType == BoardUnit.PieceType.White) value = -1.0f;
            boardState[unit.Position.x, unit.Position.y, unit.Position.z] = value;
        }
        for (int x = 0; x < board.boardSize; x++)
            for (int y = 0; y < board.boardSize; y++)
                for (int z = 0; z < board.boardSize; z++)
                    sensor.AddObservation(boardState[x, y, z]);

        float turnIndicator = (player.currentPieceType == this.pieceType) ? 1.0f : -1.0f;
        sensor.AddObservation(turnIndicator);
    }
    
    public override void OnActionReceived(ActionBuffers actions)
    {
        Vector3Int pos = new Vector3Int(actions.DiscreteActions[0], actions.DiscreteActions[1], actions.DiscreteActions[2]);
        var boardUnit = board.boardUnits.FirstOrDefault(bu => bu.Position == pos);

        // --- 优化后：现在使用高效的缓存检查 ---
        if (boardUnit != null && player.CanPlace(boardUnit))
        {
            // --- 合法移动 ---
            illegalMoveAttempts = 0;

            // === OTHELLO MODIFIED START ===
            // 黑白棋奖励：翻转的棋子越多奖励越高
            var flippedUnits = player.PlacePiece(boardUnit);
            int flipCount = flippedUnits.Count - 1; // 不包括自己
            if (flipCount > 0)
            {
                AddReward(0.1f * flipCount); // 每翻转一个棋子奖励0.1
            }
            else
            {
                AddReward(0.01f); // 只下子但没翻转，给极小奖励
            }
            agentController.EndTurn(flipCount, this.pieceType);
            // === OTHELLO MODIFIED END ===
        }
        else
        {
            // --- 非法移动 ---
            illegalMoveAttempts++;
            if (illegalMoveAttempts > MAX_ILLEGAL_ATTEMPTS || player.IsEnd())
            {
                agentController.HandleAgentForcedPass();
                illegalMoveAttempts = 0;
            }
            else
            {
                // === OTHELLO MODIFIED START ===
                AddReward(-0.05f); // 非法落子惩罚加重
                // === OTHELLO MODIFIED END ===
                RequestDecision();
            }
        }
    }
}


// --- 新增：Side Channel 的定义 ---
public class ValueSideChannel : SideChannel
{
    public event System.Action<float> OnValueReceived;

    public ValueSideChannel()
    {
        ChannelId = new System.Guid("62fbee16-419b-4ea4-a55e-387a3c7b7449");
    }

    protected override void OnMessageReceived(IncomingMessage msg)
    {
        float receivedValue = msg.ReadFloat32();
        OnValueReceived?.Invoke(receivedValue);
    }
}