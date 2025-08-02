# 可落子点高亮功能说明

## 功能概述
新增了可落子点高亮显示功能，用绿色发光效果显示当前玩家可以落子的所有位置。

## 新增文件
- `Assets/Materials/legalMoveMaterial.mat` - 可落子点高亮材质（绿色发光）
- `Assets/Materials/legalMoveMaterial.mat.meta` - 材质meta文件
- `Assets/Scripts/LegalMoveHighlightTest.cs` - 可落子点高亮功能测试脚本

## 修改的文件
- `Assets/Scripts/Board3DController.cs` - 添加了可落子点高亮相关方法
- `Assets/Scripts/Player.cs` - 集成了可落子点高亮功能

## 新增方法

### Board3DController.cs
- `HighlightLegalMoves(List<Vector3Int> legalMoves)` - 高亮显示所有可落子点
- `ClearLegalMoveHighlights()` - 清除可落子点高亮
- `ClearAllHighlights()` - 清除所有高亮（包括普通高亮和可落子点高亮）

### Player.cs
- 在 `UpdateLegalMovesCache()` 中自动调用可落子点高亮
- 在 `ResetPlayer()` 中清除所有高亮

## 使用方法

### 1. 设置材质
在Unity编辑器中：
1. 选择包含Board3DController组件的GameObject
2. 在Inspector中找到Board3DController组件
3. 将 `legalMoveMaterial.mat` 拖拽到 `Legal Move Material` 字段

### 2. 功能特点
- 自动高亮：每次更新合法移动缓存时自动高亮可落子点
- 独立管理：可落子点高亮与鼠标悬停高亮独立管理
- 颜色区分：可落子点使用绿色发光，鼠标悬停使用蓝色发光
- 自动清除：游戏重置时自动清除所有高亮

### 3. 视觉效果
- 可落子点：绿色半透明 + 绿色发光
- 鼠标悬停：蓝色半透明 + 绿色发光
- 普通状态：原始材质

### 4. 测试功能
使用 `LegalMoveHighlightTest.cs` 脚本进行功能测试：
1. 将脚本添加到场景中的GameObject上
2. 设置Player和Board3DController引用
3. 运行游戏，按T键或启动时自动测试
4. 查看Console输出确认功能正常

## 技术实现
- 使用独立的材质列表管理不同类型的高亮
- 在UpdateLegalMovesCache时自动更新可落子点显示
- 保持与现有高亮系统的兼容性

## 代码使用示例

### 手动控制可落子点高亮
```csharp
// 获取Board3DController引用
Board3DController boardController = GetComponent<Board3DController>();

// 手动高亮特定位置
List<Vector3Int> customLegalMoves = new List<Vector3Int>
{
    new Vector3Int(2, 2, 2),
    new Vector3Int(3, 2, 2),
    new Vector3Int(2, 3, 2)
};
boardController.HighlightLegalMoves(customLegalMoves);

// 清除可落子点高亮
boardController.ClearLegalMoveHighlights();

// 清除所有高亮
boardController.ClearAllHighlights();
```

### 获取当前可落子点信息
```csharp
// 获取Player引用
Player player = GetComponent<Player>();

// 获取可落子点数量
int legalMovesCount = player.GetLegalMovesCount();

// 获取可落子点列表
List<Vector3Int> legalMoves = player.GetLegalMoves();

// 检查特定位置是否可落子
bool canPlace = player.CanPlace(boardUnit);
``` 