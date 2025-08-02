using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;

public class GO3D_DecisionRequester : DecisionRequester
{
    // 设置请求决策的时间间隔（以秒为单位）
    public float decisionRequestInterval = 0.1f; // 例如，每1秒请求一次决策
    private float lastDecisionRequestTime; // 记录上一次请求决策的时间
    public Player player;

    public void Start()
    {
        lastDecisionRequestTime = Time.time;
    }

    protected override bool ShouldRequestDecision(DecisionRequestContext context)
    {
        // 检查是否已经过了设定的时间间隔
        if (Time.time - lastDecisionRequestTime >= decisionRequestInterval)
        {
            // 更新上一次请求决策的时间
            lastDecisionRequestTime = Time.time;
            // 只有在GO3D_Agent的pieceType与当前玩家的pieceType相同时才请求决策
            return GetComponent<GO3D_Agent>().pieceType == player.currentPieceType;
        }
        // 如果没有过时间间隔，则不请求决策
        return false;
    }

    protected override bool ShouldRequestAction(DecisionRequestContext context)
    {
        // 检查是否已经过了设定的时间间隔
        if (Time.time - lastDecisionRequestTime >= decisionRequestInterval)
        {
            // 只有在GO3D_Agent的pieceType与当前玩家的pieceType相同时才请求行动
            return GetComponent<GO3D_Agent>().pieceType == player.currentPieceType;
        }
        // 如果没有过时间间隔，则不请求行动
        return false;
    }
}

