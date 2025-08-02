using UnityEngine;
using System.Collections.Generic;
using Unity.MLAgents; // 需要引入
using Unity.MLAgents.SideChannels; // 需要引入
using System.Text;

public struct ScoreData
{
    public float BlackScore;
    public float WhiteScore;
}

public class AgentController : MonoBehaviour
{
    // --- Public References (ensure these are assigned in the Inspector) ---
    public Player player;
    public GameOverController gameover;
    public Board3DController board;
    public GO3D_Agent agentWhiteEasy; // Assuming you have these for level switching
    public GO3D_Agent agentBlackEasy;
    public UnityEngine.UI.Toggle agentWhiteToggle;
    public UnityEngine.UI.Toggle agentBlackToggle;

    // --- Private State ---
    private GO3D_Agent agentWhite; // The currently active white agent
    private GO3D_Agent agentBlack; // The currently active black agent
    private bool useAgentWhite;
    private bool useAgentBlack;
    private bool lastTurnWasAPass = false;

    // --- Resignation Logic Variables ---
    private Dictionary<BoardUnit.PieceType, int> resignationCounters;
    private const float RESIGNATION_THRESHOLD = -0.98f;
    private const int RESIGNATION_PATIENCE = 5;

    private TerminationSideChannel terminationSideChannel; 
    private ValueSideChannel valueSideChannel;
    private GameSummarySideChannel gameSummarySideChannel;

    void Awake()
    {
        Debug.Log("--- UNITY LOG: AgentController.Awake() - START ---");

        // 1. 创建全局唯一的Side Channel实例
        valueSideChannel = new ValueSideChannel();
        // 2. 注册这个唯一的Channel
        SideChannelManager.RegisterSideChannel(valueSideChannel);

        gameSummarySideChannel = new GameSummarySideChannel(); // [新增]
        SideChannelManager.RegisterSideChannel(gameSummarySideChannel); // [新增]

        terminationSideChannel = new TerminationSideChannel();
        SideChannelManager.RegisterSideChannel(terminationSideChannel);

        Debug.Log("--- UNITY LOG: Side Channels have been registered. ---");    

        // 修改：默认设置为false（人-人对战），而不是true（AI-AI对战）
        if (gameover != null && gameover.isTrainingMode)
        {
            if(agentWhiteToggle != null) agentWhiteToggle.isOn = false;
            if(agentBlackToggle != null) agentBlackToggle.isOn = false;
        }
        
        Debug.Log("ValueSideChannel has been created and registered by AgentController.");
        Debug.Log("--- UNITY LOG: AgentController.Awake() - END ---");
    }

    void Start()
    {
        Debug.Log("--- UNITY LOG: AgentController.Start() - START ---");

        resignationCounters = new Dictionary<BoardUnit.PieceType, int>
        {
            { BoardUnit.PieceType.Black, 0 },
            { BoardUnit.PieceType.White, 0 }
        };

        // Default to easy agents at the start
        ChangeLevelOfAgent(0); 

        ResetGameEnvironment(); 

        Debug.Log("--- UNITY LOG: AgentController.Start() - END. Initial decision requested. ---");
    }

    void OnDestroy()
    {
        // 当AgentController被销毁时（例如切换场景），注销Side Channel
        if (Academy.IsInitialized)
        {
            SideChannelManager.UnregisterSideChannel(valueSideChannel);
            SideChannelManager.UnregisterSideChannel(gameSummarySideChannel);
            SideChannelManager.UnregisterSideChannel(terminationSideChannel);
        }
    }

    public void ResetGameEnvironment()
    {
        // Debug.Log("--- AgentController: Resetting Game Environment ---");

        // 1. 重置游戏核心组件
        if (board != null) board.RegenerateBoard();

        if (player != null) player.ResetPlayer();
        
        if (gameover != null) gameover.reboot();

        // 2. 重置裁判的内部状态
        lastTurnWasAPass = false;
        if (resignationCounters != null)
        {
            resignationCounters[BoardUnit.PieceType.Black] = 0;
            resignationCounters[BoardUnit.PieceType.White] = 0;
        }

        // 3. 游戏开始，总是黑方先下。如果黑方是AI，请求决策。
        if (useAgentBlack && agentBlack != null)
        {
            agentBlack.RequestDecision();
        }
    }

    public void ChangeLevelOfAgent(int level)
    {
        if(agentWhite != null) agentWhite.gameObject.SetActive(false);
        if(agentBlack != null) agentBlack.gameObject.SetActive(false);
        
        agentBlack = agentBlackEasy;
        agentWhite = agentWhiteEasy;
        
        // 3. 将唯一的Channel实例传递给两个Agent
        agentBlack.SetValueChannel(valueSideChannel);
        agentWhite.SetValueChannel(valueSideChannel);

        OnToggleStateChanged();
    }

    /// <summary>
    /// The core referee method, called after every move.
    /// </summary>
    public void EndTurn(int capturedCount, BoardUnit.PieceType actingPlayerColor) 
    {
        var actingAgent = (actingPlayerColor == BoardUnit.PieceType.Black) ? agentBlack : agentWhite;
        var opponentAgent = (actingPlayerColor == BoardUnit.PieceType.Black) ? agentWhite : agentBlack;
        bool useOpponentAgent = (actingPlayerColor == BoardUnit.PieceType.Black) ? useAgentWhite : useAgentBlack;

        // [修正] 修复提子奖励逻辑
        if (capturedCount > 0)
        {
            // 奖励主动提子方
            if ((actingPlayerColor == BoardUnit.PieceType.Black && useAgentBlack) || (actingPlayerColor == BoardUnit.PieceType.White && useAgentWhite))
            {
                actingAgent.AddReward(0.1f * capturedCount);
            }
            // 惩罚被提子方
            if (useOpponentAgent)
            {
                opponentAgent.AddReward(-0.1f * capturedCount);
            }
        }
        
        // 检查是否认输
        if (CheckForResignation(actingAgent, actingPlayerColor)) { return; }

        // 更新棋盘合法走位并检查是否需要PASS
        //player.UpdateLegalMovesCache();
        if (player.IsEnd())
        {
            HandlePassTurn();
        }
        else
        {
            lastTurnWasAPass = false;
            RequestNextAgentDecision();
        }
    }
    
    /// <summary>
    /// Handles the logic when the current player has no legal moves and must pass.
    /// </summary>
    private void HandlePassTurn()
    {
        if (lastTurnWasAPass)
        {
            // 连续两次PASS，游戏结束
            // [重构] 彻底解耦计分与UI
            // 1. 先在GameOverController中计算好分数
            gameover.CalculateFinalScores(); 
            // 2. 然后从它那里获取一个干净的分数数据
            ScoreData scores = gameover.GetScores(); // 你需要在GameOverController中实现这个方法

            // 3. 根据得分决定最终奖励
            float blackReward = (scores.BlackScore > scores.WhiteScore) ? 1.0f : -1.0f;
            float whiteReward = (scores.WhiteScore > scores.BlackScore) ? 1.0f : -1.0f;
            if (scores.BlackScore == scores.WhiteScore) {
                blackReward = 0.5f;
                whiteReward = 0.5f;
            }

            // 4. 分发奖励并结束回合
            DistributeFinalRewardsAndEndEpisodes("Double Pass", blackReward, whiteReward);
        }
        else
        {
            // 第一次PASS
            lastTurnWasAPass = true;
            player.AdvanceTurnForPass(); // 轮到对方
            RequestNextAgentDecision(); // 请求对方决策
        }
    }
    
    /// <summary>
    /// This is called by an Agent when it gets stuck and cannot find a legal move after many tries.
    /// </summary>
    public void HandleAgentForcedPass()
    {
        // AI卡住被强制PASS，逻辑与普通PASS相同
        HandlePassTurn();
    }

    /// <summary>
    /// Checks the agent's self-assessed value and ends the game if it resigns.
    /// </summary>
    /// <returns>True if the agent resigned, false otherwise.</returns>
    private bool CheckForResignation(GO3D_Agent agent, BoardUnit.PieceType color)
    {
        if (agent == null || !agent.gameObject.activeInHierarchy || agent.LastReceivedValue == 0) return false;

        if (agent.LastReceivedValue < RESIGNATION_THRESHOLD)
        {
            resignationCounters[color]++;
        }
        else
        {
            resignationCounters[color] = 0;
        }

        if (resignationCounters[color] >= RESIGNATION_PATIENCE)
        {
            float blackReward = (color == BoardUnit.PieceType.Black) ? -1.0f : 1.0f;
            float whiteReward = (color == BoardUnit.PieceType.White) ? -1.0f : 1.0f;
            string winner = (color == BoardUnit.PieceType.Black) ? "White" : "Black";
            DistributeFinalRewardsAndEndEpisodes($"{color} Resigned", blackReward, whiteReward);
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// Distributes final rewards (+1 win, -1 lose, 0.5 draw) and ends the episode for active agents.
    /// </summary>
    private void DistributeFinalRewardsAndEndEpisodes(string reason, float blackFinalReward, float whiteFinalReward)
    {
        // 1. 获取最终的累计奖励用于发送日志
        float blackTotalCumulativeReward = useAgentBlack ? agentBlack.GetCumulativeReward() : 0f;
        float whiteTotalCumulativeReward = useAgentWhite ? agentWhite.GetCumulativeReward() : 0f;
        
        string winner = "Draw";
        if (blackFinalReward > whiteFinalReward) winner = "Black";
        else if (whiteFinalReward > blackFinalReward) winner = "White";

        // 2. 发送游戏总结给Python端
        gameSummarySideChannel.SendGameSummary(winner, blackTotalCumulativeReward, whiteTotalCumulativeReward);

        float winnerCode = 0.0f; // 默认平局
        if (blackFinalReward > whiteFinalReward) {
            winnerCode = 1.0f; // 黑方胜
        } else if (whiteFinalReward > blackFinalReward) {
            winnerCode = -1.0f; // 白方胜
        }
        
        terminationSideChannel.SendWinner(winnerCode);
        Debug.Log($"[TerminationSideChannel] Sent winner code ({winnerCode}) to Python for evaluation.");

        // 3. [修正] 使用 SetReward 确保最终奖励信号的纯粹性，并结束回合
        if (useAgentBlack) 
        { 
            agentBlack.SetReward(blackFinalReward); 
            agentBlack.EndEpisode(); 
        }
        if (useAgentWhite) 
        { 
            agentWhite.SetReward(whiteFinalReward); 
            agentWhite.EndEpisode(); 
        }
    }
    
    // --- Helper and UI Methods ---
    
    private void ApplyCapturePenalty(int capturedCount, BoardUnit.PieceType actingPlayerColor)
    {
        // If Black acted and captured pieces, penalize White agent (if active)
        if (actingPlayerColor == BoardUnit.PieceType.Black && useAgentWhite)
        {
            agentWhite.AddReward(-0.1f * capturedCount);
            Debug.Log($"White Agent lost {capturedCount} pieces. Reward: -{0.1f * capturedCount}");
        }
        // If White acted and captured pieces, penalize Black agent (if active)
        else if (actingPlayerColor == BoardUnit.PieceType.White && useAgentBlack)
        {
            agentBlack.AddReward(-0.1f * capturedCount);
            Debug.Log($"Black Agent lost {capturedCount} pieces. Reward: -{0.1f * capturedCount}");
        }
    }

    private void RequestNextAgentDecision()
    {
        bool isNextTurnWhite = player.currentStep % 2 != 0;
        if (isNextTurnWhite && useAgentWhite)
        {
            agentWhite.RequestDecision();
        }
        else if (!isNextTurnWhite && useAgentBlack)
        {
            agentBlack.RequestDecision();
        }
    }

    public void OnToggleStateChanged()
    {
        useAgentWhite = agentWhiteToggle.isOn;
        useAgentBlack = agentBlackToggle.isOn;
        
        // 添加调试信息
        Debug.Log($"OnToggleStateChanged - useAgentWhite: {useAgentWhite}, useAgentBlack: {useAgentBlack}");
        
        // 在使用agent引用之前，先检查它是否为null
        if (agentWhite != null)
        {
            agentWhite.gameObject.SetActive(useAgentWhite);
        }
        if (agentBlack != null)
        {
            agentBlack.gameObject.SetActive(useAgentBlack);
        }
        
        // 如果因为某些原因，在轮到AI时，玩家才激活它，我们应立即请求决策
        if (player == null) return; // 增加对player的检查

        bool isWhiteTurnNow = player.currentPieceType == BoardUnit.PieceType.White;
        if (isWhiteTurnNow && useAgentWhite && agentWhite != null)
        {
            agentWhite.RequestDecision();
        }
        else if (!isWhiteTurnNow && useAgentBlack && agentBlack != null)
        {
            agentBlack.RequestDecision();
        }
    }
    
    public bool IsTurnOfAgent()
    {
        bool isAgentTurn = (player.currentPieceType == BoardUnit.PieceType.White && useAgentWhite) ||
               (player.currentPieceType == BoardUnit.PieceType.Black && useAgentBlack);
        
        // 添加调试信息
        //Debug.Log($"IsTurnOfAgent - CurrentPieceType: {player.currentPieceType}, useAgentWhite: {useAgentWhite}, useAgentBlack: {useAgentBlack}, isAgentTurn: {isAgentTurn}");
        
        return isAgentTurn;
    }
}

public class GameSummarySideChannel : SideChannel
{
    // GUID必须与Python中的完全一致
    public GameSummarySideChannel()
    {
        ChannelId = new System.Guid("E555A25B-5431-492E-8159-42747555D422");
    }

    // 我们只从C#发送，不接收，所以这个方法是空的
    protected override void OnMessageReceived(IncomingMessage msg) { }

    // 公共方法，用于发送字符串消息
    public void SendGameSummary(string winner, float blackReward, float whiteReward)
    {
        using (var msg = new OutgoingMessage())
        {
            msg.WriteString(winner);
            msg.WriteFloat32(blackReward);
            msg.WriteFloat32(whiteReward);
            QueueMessageToSend(msg);
        }
    }
}