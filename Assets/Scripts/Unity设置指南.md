# 🎮 Unity设置指南 - 可落子点高亮功能

## 📋 设置步骤

### 1. 材质准备

#### 创建高亮材质
1. 在Project窗口中右键 → Create → Material
2. 命名为 `LegalMovesHighlightMaterial`
3. 设置材质属性：
   - **Shader**: Standard
   - **Albedo**: 橙色 `{R: 1, G: 0.8, B: 0.2, A: 0.8}`
   - **Metallic**: 0
   - **Smoothness**: 0.5
   - **Rendering Mode**: Transparent

#### 创建普通高亮材质（可选）
1. 创建另一个材质，命名为 `HighlightMaterial`
2. 设置材质属性：
   - **Shader**: Standard
   - **Albedo**: 绿色 `{R: 0.2, G: 1, B: 0.2, A: 0.6}`
   - **Rendering Mode**: Transparent

### 2. Board3DController设置

1. 在Hierarchy中找到Board3DController对象
2. 在Inspector中找到"高亮支持"区域
3. 设置以下字段：
   - **Highlight Material**: 拖入 `HighlightMaterial`（可选）
   - **Normal Material**: 拖入默认棋盘材质
   - **Legal Moves Highlight Material**: 拖入 `LegalMovesHighlightMaterial`

### 3. Player设置

1. 在Hierarchy中找到Player对象
2. 在Inspector中确认：
   - **Board3DController**: 已正确引用Board3DController对象
   - **DEBUG**: 可以勾选以启用调试日志

### 4. 测试脚本设置（可选）

#### LegalMovesHighlighter
1. 在场景中创建空GameObject，命名为"LegalMovesHighlighter"
2. 添加 `LegalMovesHighlighter.cs` 脚本
3. 在Inspector中可以调整：
   - **Enable Debug**: 是否启用调试
   - **Test Highlight Key**: 测试快捷键（默认H）
   - **Clear Highlight Key**: 清除快捷键（默认C）
   - **Info Key**: 信息快捷键（默认I）

#### SimpleHighlightTester
1. 在场景中创建空GameObject，命名为"SimpleHighlightTester"
2. 添加 `SimpleHighlightTester.cs` 脚本
3. 在Inspector中可以调整：
   - **Test Key**: 测试快捷键（默认空格）
   - **Test Duration**: 测试持续时间（默认3秒）

## 🔍 验证设置

### 1. 运行游戏
1. 点击Play按钮
2. 查看Console输出，应该看到：
   ```
   🟢 LegalMovesHighlighter 已初始化
   ✅ 找到Player组件
   ✅ 找到Board3DController组件
   UpdateLegalMovesCache - Step: 0, CurrentPieceType: Black
   🟢 已高亮显示 X 个可落子点
   ```

### 2. 测试功能
- **H键**：手动测试高亮功能
- **C键**：清除所有高亮
- **I键**：显示游戏信息
- **空格键**：快速测试（如果添加了SimpleHighlightTester）

### 3. 检查材质设置
1. 在LegalMovesHighlighter对象上右键
2. 选择"检查材质设置"
3. 查看Console输出，确认所有材质都已正确设置

## 🐛 常见问题

### 问题1：高亮不显示
**可能原因**：
- 材质未设置
- 材质颜色太暗或透明度太低
- Renderer组件缺失

**解决方法**：
1. 检查Board3DController的材质设置
2. 调整材质的颜色和透明度
3. 确认BoardUnit预制体有Renderer组件

### 问题2：高亮颜色不对
**可能原因**：
- 使用了错误的材质
- 材质设置不正确

**解决方法**：
1. 检查Legal Moves Highlight Material设置
2. 调整材质的Albedo颜色
3. 确保Rendering Mode设置为Transparent

### 问题3：高亮闪烁或消失
**可能原因**：
- 其他脚本覆盖了材质
- 高亮清除逻辑有问题

**解决方法**：
1. 检查是否有其他脚本修改材质
2. 确认ClearLegalMovesHighlight方法正常工作
3. 查看Console是否有错误信息

## 📊 性能优化建议

1. **材质优化**：
   - 使用简单的Shader
   - 避免复杂的纹理
   - 合理设置透明度

2. **更新频率**：
   - 只在必要时更新高亮
   - 使用缓存机制避免重复计算

3. **内存管理**：
   - 及时清除不需要的高亮
   - 避免创建过多材质实例

## 🎯 自定义设置

### 颜色自定义
可以修改材质的Albedo颜色来改变高亮效果：
- **橙色**：`{R: 1, G: 0.8, B: 0.2, A: 0.8}`（推荐）
- **绿色**：`{R: 0.2, G: 1, B: 0.2, A: 0.6}`
- **蓝色**：`{R: 0.2, G: 0.6, B: 1, A: 0.6}`
- **黄色**：`{R: 1, G: 1, B: 0.2, A: 0.8}`

### 透明度设置
- **完全不透明**：A = 1.0
- **半透明**：A = 0.6-0.8（推荐）
- **高度透明**：A = 0.3-0.5

## 📞 技术支持

如果遇到问题：
1. 查看Console输出的调试信息
2. 使用测试脚本进行诊断
3. 检查材质设置是否正确
4. 参考详细的使用说明文档 