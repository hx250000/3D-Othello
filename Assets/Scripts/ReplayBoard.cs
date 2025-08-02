using System.Collections.Generic;
using UnityEngine;
using System.Linq; // 引入Linq以便在其他地方可能使用

public class ReplayBoard : MonoBehaviour
{
    // 存储每一步的棋盘状态（纯数据）
    private List<List<SimpleBoardUnit>> boardHistory = new List<List<SimpleBoardUnit>>();
    private int currentStepCount = 0;

    /// <summary>
    /// 获取指定步骤的棋盘状态记录。
    /// </summary>
    /// <param name="step">要获取的步骤编号</param>
    /// <returns>一个包含该步骤所有棋子状态的列表</returns>
    public List<SimpleBoardUnit> GetReplayBoardUnits(int step)
    {
        if (step < 0 || step >= boardHistory.Count)
        {
            Debug.LogError($"ReplayBoard Error: Attempted to get an invalid step: {step}");
            return null;
        }
        // 返回列表的副本，防止外部代码意外修改历史记录
        return new List<SimpleBoardUnit>(boardHistory[step]);
    }

    /// <summary>
    /// [已修正] 接收从Player脚本转换好的SimpleBoardUnit列表，并将其存入历史记录。
    /// </summary>
    /// <param name="simpleBoardState">当前回合的棋盘状态（纯数据列表）</param>
    public void SendCurrentBoardUnits(List<SimpleBoardUnit> simpleBoardState)
    {
        // 直接添加已经转换好的列表，无需再进行任何转换。
        // Player脚本已经为我们创建了一个新的List，所以这里是安全的。
        boardHistory.Add(simpleBoardState);
        currentStepCount++;
    }

    /// <summary>
    /// 当悔棋时，将最后一步记录从历史中移除。
    /// </summary>
    public void DeleteStep()
    {
        if (currentStepCount > 0)
        {
            // 移除最后一个元素
            boardHistory.RemoveAt(currentStepCount - 1);
            currentStepCount--;
        }
    }

    /// <summary>
    /// 重置回放系统，清空所有历史记录。
    /// </summary>
    public void ResetReplay()
    {
        boardHistory.Clear();
        currentStepCount = 0;
    }
}