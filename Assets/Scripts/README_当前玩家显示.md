# 当前玩家显示功能使用说明

## 功能描述
在游戏画面右上角显示当前落子方的功能。

## 使用方法

### 方法一：一键创建（最简单）
1. 在场景中创建一个空的GameObject，命名为"UISetup"
2. 添加 `QuickUISetup.cs` 脚本
3. 在Inspector中右键点击脚本组件，选择"创建当前玩家显示UI"
4. 完成！UI会自动创建并设置到正确位置

### 方法二：手动设置
1. 在Canvas下创建一个空的GameObject，命名为"CurrentPlayerDisplay"
2. 添加 `CurrentPlayerDisplay.cs` 脚本
3. 创建一个子GameObject，命名为"PlayerText"
4. 添加TextMeshProUGUI组件
5. 在CurrentPlayerDisplay脚本的Inspector中设置：
   - Player Text: 拖入PlayerText的TextMeshProUGUI组件
6. 确保"Auto Setup Position"已勾选（默认已勾选）
7. 运行游戏，UI会自动设置到右上角

**注意：** 如果自动设置不工作，请参考 `UI位置设置指南.md` 文件中的详细说明。

## 显示效果
- **黑方回合**：白色文字，显示"黑方回合"
- **白方回合**：黑色文字，显示"白方回合"
- **等待状态**：灰色文字，显示"等待开始"

## 自定义设置
可以在Inspector中修改显示文本：
- Black Turn Text: 黑方回合文本
- White Turn Text: 白方回合文本
- Waiting Text: 等待状态文本

## 注意事项
1. 确保场景中有Canvas组件
2. 确保场景中有Player组件
3. 确保项目中已导入TextMeshPro包
4. UI会自动跟随游戏状态更新 