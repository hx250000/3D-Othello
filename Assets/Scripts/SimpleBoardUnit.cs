using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleBoardUnit
{
    // 棋子种类枚举
    public BoardUnit.PieceType PieceType { get; set; }

    // 眼的类型枚举
    public BoardUnit.EyeType EyeType { get; set; }

    // 三维位置
    public Vector3Int Position { get; set; }

    // 构造函数
    public SimpleBoardUnit(BoardUnit.PieceType pieceType, BoardUnit.EyeType eyeType, Vector3Int position)
    {
        PieceType = pieceType;
        EyeType = eyeType;
        Position = position;
    }
}
