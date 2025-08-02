// 文件: TerminationSideChannel.cs

using System;
using Unity.MLAgents.SideChannels;

public class TerminationSideChannel : SideChannel
{
    public TerminationSideChannel()
    {
        // 这个UUID必须和 match_runner.py 中的严格一致！
        ChannelId = new Guid("1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d");
    }

    // 我们从Python端不接收消息，所以这个方法是空的
    protected override void OnMessageReceived(IncomingMessage msg) { }

    // ---【关键修改】新增一个公共方法，专门用于发送胜负编码 ---
    // 这个方法可以被 AgentController 等其他脚本安全地调用
    public void SendWinner(float winnerCode)
    {
        using (var msgOut = new OutgoingMessage())
        {
            msgOut.WriteFloat32(winnerCode);
            // 从类的内部调用受保护的 QueueMessageToSend 方法是完全允许的
            QueueMessageToSend(msgOut);
        }
    }
}