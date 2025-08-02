# UI位置设置指南

## 方法一：自动设置（推荐）

### 步骤1：创建UI结构
1. 在Canvas下创建一个空的GameObject，命名为"CurrentPlayerDisplay"
2. 添加 `CurrentPlayerDisplay.cs` 脚本
3. 创建一个子GameObject，命名为"PlayerText"
4. 添加TextMeshProUGUI组件

### 步骤2：设置组件引用
1. 选中"CurrentPlayerDisplay"对象
2. 在Inspector中找到CurrentPlayerDisplay脚本
3. 将"PlayerText"对象拖拽到"Player Text"字段中

### 步骤3：启用自动位置设置
1. 确保"Auto Setup Position"选项已勾选（默认已勾选）
2. 运行游戏，UI会自动设置到右上角

## 方法二：手动设置

### 步骤1：设置锚点
1. 选中"CurrentPlayerDisplay"对象
2. 在Inspector中找到RectTransform组件
3. 点击锚点预设按钮（右上角的方形图标）
4. 选择右上角锚点（右上角的点）

### 步骤2：设置位置
1. 在RectTransform组件中：
   - Anchor Min: X=1, Y=1
   - Anchor Max: X=1, Y=1
   - Pivot: X=1, Y=1
   - Anchored Position: X=-50, Y=-50
   - Size Delta: X=200, Y=60

## 方法三：使用Context Menu

### 步骤1：右键设置
1. 选中"CurrentPlayerDisplay"对象
2. 在Inspector中右键点击CurrentPlayerDisplay脚本组件
3. 选择"手动设置UI位置"

## 常见问题解决

### 问题1：UI不显示
**解决方案：**
- 检查Canvas的Render Mode是否为"Screen Space - Overlay"
- 确保Canvas的Scale Mode设置正确
- 检查UI元素的Active状态

### 问题2：位置不正确
**解决方案：**
- 确保锚点设置正确（右上角）
- 检查Pivot设置（应该是1,1）
- 调整Anchored Position的值

### 问题3：大小不合适
**解决方案：**
- 在脚本的Inspector中调整"Size"参数
- 或直接在RectTransform中调整"Size Delta"

### 问题4：文本不显示
**解决方案：**
- 确保TextMeshProUGUI组件已正确添加
- 检查文本颜色是否与背景对比度足够
- 确保字体资源已导入

## 调试技巧

### 1. 查看UI边界
- 在Scene视图中，UI元素会显示为蓝色边框
- 确保边框在屏幕右上角可见

### 2. 使用Debug.Log
- 脚本会在控制台输出"UI位置已自动设置到右上角"
- 如果没有看到这个消息，检查脚本是否正确运行

### 3. 临时调整位置
- 在Play模式下，可以在Inspector中实时调整位置参数
- 找到合适的位置后，记录参数值

## 推荐设置

### 默认参数
- Position: (-50, -50)
- Size: (200, 60)
- Anchor: 右上角
- Pivot: (1, 1)

### 不同屏幕尺寸的调整
- 小屏幕：Position (-30, -30), Size (150, 50)
- 大屏幕：Position (-80, -80), Size (250, 80)

## 注意事项
1. 确保Canvas的Render Mode设置正确
2. UI元素必须是Canvas的子对象
3. 如果使用自动设置，确保"Auto Setup Position"已勾选
4. 位置参数是相对于屏幕右上角的偏移量 