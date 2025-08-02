using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class GameOverController : MonoBehaviour
{
    public bool isTrainingMode = false; // 默认为 true，即开启训练模式
    public MessageBox messageBox;

    private int[,,] color_matrix;

    public class PieceSum
    {
        public string Color { get; set; }
        public float Mu { get; set; }
        public float Zi { get; set; }
        public float He { get; set; }
    }

    public PieceSum blackSum = new PieceSum { Color = "Black", Mu = 0, Zi = 0, He = 0 };
    public PieceSum whiteSum = new PieceSum { Color = "White", Mu = 0, Zi = 0, He = 0 };

    private ScoreData finalScores;

    public Board3DController board3DController;
    public Player player;
    public ReplayBoard replayBoard;

    List<BoardUnit> currentBoardUnits = new List<BoardUnit>();

    void Start()
    {
        // 强制设置为手动模式，覆盖Inspector中的设置
        //isTrainingMode = false;
        Debug.Log($"[Gameover] Start() - isTrainingMode forced to: {isTrainingMode}");
    }

    public void CalculateFinalScores()
    {
        // 1. 获取最新的棋盘状态
        List<BoardUnit> currentBoardUnits = board3DController.GetCurrentBoardUnitList();

        // 2. 清空上次的计分结果
        ResetScoreInternal();

        // === OTHELLO MODIFIED START ===
        // 只统计棋盘上黑白棋子数量，不再计算地、领地等
        int blackCount = 0;
        int whiteCount = 0;
        foreach (var unit in currentBoardUnits)
        {
            if (unit.CurrentPieceType == BoardUnit.PieceType.Black) blackCount++;
            else if (unit.CurrentPieceType == BoardUnit.PieceType.White) whiteCount++;
        }
        blackSum.Zi = blackCount;
        blackSum.Mu = 0;
        blackSum.He = blackCount;
        whiteSum.Zi = whiteCount;
        whiteSum.Mu = 0;
        whiteSum.He = whiteCount;
        // === OTHELLO MODIFIED END ===

        // 4. 将计算结果存储到私有变量中
        finalScores = new ScoreData
        {
            BlackScore = blackSum.He,
            WhiteScore = whiteSum.He
        };

        // 5. 打印调试信息（在编辑器和正式对局中都显示）
        Debug.Log($"[Gameover] Scores Calculated -> Black: {finalScores.BlackScore}, White: {finalScores.WhiteScore}");
    }

    public ScoreData GetScores()
    {
        return finalScores;
    }

    public void OnEndButtonClicked()
    {
        Debug.Log("[Gameover] End button clicked!");
        Debug.Log($"[Gameover] isTrainingMode: {isTrainingMode}");
        Debug.Log($"[Gameover] messageBox: {(messageBox != null ? "not null" : "null")}");
        Debug.Log($"[Gameover] GameObject name: {gameObject.name}");
        Debug.Log($"[Gameover] Instance ID: {GetInstanceID()}");
        
        // 在训练模式下，这个按钮不应该有任何作用，因为逻辑由AgentController驱动
        if (isTrainingMode) 
        {
            Debug.Log("[Gameover] Training mode is enabled, End button ignored.");
            return;
        }

        Debug.Log("[Gameover] Manual mode - calculating final scores...");
        
        // 手动模式下，计算分数并显示结果
        CalculateFinalScores();

        // === OTHELLO MODIFIED START ===
        string text = $"Black Score: {blackSum.He}\n" +
                      $"White Score: {whiteSum.He}\n\n";
        // === OTHELLO MODIFIED END ===

        if (blackSum.He > whiteSum.He)
        {
            text += "Black Wins!";
        }
        else if (whiteSum.He > blackSum.He)
        {
            text += "White Wins!";
        }
        else
        {
            text += "It's a Draw!";
        }
        Debug.Log($"[Gameover] {text}");
        if (messageBox != null)
        {
            messageBox.ShowMessageBox(text);
            Debug.Log("[Gameover] MessageBox should be displayed.");
        }
        else
        {
            Debug.LogError("[Gameover] MessageBox is null! Cannot display result.");
        }
    }

    public void OnRestartButtonClicked()
    {
        reboot();
    }
    public void OnBackButtonClicked()
    {
        player.HuiQi();
    }
    public void reboot()
    {
        //board3DController.ResetBoard();
        replayBoard.ResetReplay();
        player.ResetPlayer();
        ResetScoreInternal();
    }

    // === OTHELLO MODIFIED START ===
    // 以下围棋相关函数可删除：
    // public void CalculateSum(List<BoardUnit> boardUnits)
    // void Color_Matrix_Init()
    // private void CountTerritoryAndPieces(List<BoardUnit> boardUnits)
    // private Vector3Int[] GetNeighbors(Vector3Int pos)
    // === OTHELLO MODIFIED END ===

    public void ResetScore()
    {
        blackSum.He = 0;
        whiteSum.He = 0;
        // 如果有其他累计变量，一起清空
    }

    // 新增：公共方法用于切换训练模式
    public void SetTrainingMode(bool trainingMode)
    {
        isTrainingMode = trainingMode;
        Debug.Log($"[Gameover] Training mode set to: {isTrainingMode}");
    }

    // 新增：公共方法用于获取当前模式
    public bool GetTrainingMode()
    {
        return isTrainingMode;
    }

    private void ResetScoreInternal()
    {
        blackSum = new PieceSum { Color = "Black", Mu = 0, Zi = 0, He = 0 };
        whiteSum = new PieceSum { Color = "White", Mu = 0, Zi = 0, He = 0 };
        finalScores = new ScoreData { BlackScore = 0, WhiteScore = 0 };
    }
}
