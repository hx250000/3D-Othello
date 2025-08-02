using UnityEngine;

/// <summary>
/// 简单的输入测试脚本
/// 用于验证键盘输入是否正常工作
/// </summary>
public class InputTest : MonoBehaviour
{
    void Update()
    {
        // 测试各种按键
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("🎯 InputTest: P键被按下！");
        }
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("🎯 InputTest: 空格键被按下！");
        }
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            Debug.Log("🎯 InputTest: A键被按下！");
        }
        
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Debug.Log("🎯 InputTest: 回车键被按下！");
        }
        
        // 测试鼠标输入
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("🎯 InputTest: 鼠标左键被按下！");
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("🎯 InputTest: 鼠标右键被按下！");
        }
    }
} 