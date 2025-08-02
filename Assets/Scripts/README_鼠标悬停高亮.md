# 鼠标悬停高亮功能说明

## 功能概述
为3D黑白棋游戏添加了鼠标悬停高亮功能，当鼠标悬停在棋盘单元上时，该单元会显示高亮效果。

## 实现方式

### 1. BoardUnit类修改
- 添加了 `hoverHighlightMaterial` 字段用于设置高亮材质
- 添加了 `OnMouseEnter()` 和 `OnMouseExit()` 事件处理
- 自动添加Collider组件以支持鼠标交互

### 2. 新增材质
- 创建了 `hoverHighlightMaterial.mat` 高亮材质
- 材质颜色设置为黄色半透明，带有发光效果

### 3. Board3DController增强
- 添加了 `HighlightSingleUnit()` 方法用于高亮单个棋子
- 保持了原有的平面高亮功能

## 使用方法

### 1. 设置材质
1. 在Unity编辑器中打开Board Cell预制体
2. 在BoardUnit组件的Inspector面板中找到"Hover Highlight Material"字段
3. 将 `hoverHighlightMaterial.mat` 拖拽到该字段中

### 2. 测试功能
1. 运行游戏
2. 将鼠标悬停在任意棋盘单元上
3. 观察该单元是否显示黄色高亮效果
4. 移开鼠标，观察高亮效果是否消失

### 3. 可选测试脚本
- 将 `HoverTest.cs` 脚本添加到场景中的任意GameObject上
- 启用 `enableDebugLogs` 可以在Console中看到悬停位置信息

## 技术细节

### 材质切换机制
1. 鼠标进入时保存原始材质
2. 应用高亮材质
3. 鼠标离开时恢复原始材质

### 自动Collider添加
- 如果BoardUnit没有Collider组件，会自动添加BoxCollider
- 确保鼠标交互功能正常工作

### 兼容性
- 与现有的平面高亮功能兼容
- 不影响原有的游戏逻辑

## 故障排除

### 高亮不显示
1. 检查 `hoverHighlightMaterial` 是否已正确设置
2. 确认BoardUnit有Collider组件
3. 检查材质是否正确导入

### 高亮不消失
1. 检查 `OnMouseExit()` 事件是否正常触发
2. 确认原始材质保存和恢复逻辑

### 性能问题
- 材质切换是轻量级操作，不会影响性能
- 如果遇到性能问题，可以调整高亮材质的复杂度

## 自定义

### 修改高亮颜色
1. 在Unity中打开 `hoverHighlightMaterial.mat`
2. 修改 `_Color` 和 `_EmissionColor` 属性
3. 保存材质文件

### 添加动画效果
可以在 `ApplyHoverHighlight()` 和 `RemoveHoverHighlight()` 方法中添加动画逻辑。

## 注意事项
- 确保高亮材质使用透明渲染模式
- 避免与现有的平面高亮功能冲突
- 测试在不同光照条件下的显示效果 