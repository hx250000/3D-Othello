using UnityEngine;
using UnityEngine.UI;

public class GameStartController : MonoBehaviour
{
    // 将要禁用的组件的游戏对象
    public GameObject Panels;
    // 将要启用的组件的游戏对象
    public GameObject Player;
    public GameObject End;
    public CameraController CameraController;
    public Board3DController BoardController;
    
    /*public bool agentWhiteToggle;
    public bool agentBlackToggle;*/

    private void Awake()
    {
        // 这是一个预处理指令。下面的代码只会在我们为服务器构建时被编译进去。
#if UNITY_SERVER
        // 打印一条日志，方便我们在服务器日志中确认它是否生效
        Debug.Log("UNITY_SERVER build detected. Skipping UI and starting game automatically.");
        
        // 直接调用核心的游戏启动序列
        StartGameplay();
#endif
    }

    // Start按钮的点击事件调用的方法
    public void OnStartButtonClicked()
    {
        // 在编辑器或PC版本中，点击按钮时，调用同样的核心启动序列
        Debug.Log("Start button clicked. Starting game.");
        StartGameplay();
    }

    // 禁用指定游戏对象的所有组件
    private void DisableComponents(GameObject obj)
    {
        if (obj != null)
        {
            foreach (Behaviour component in obj.GetComponents<Behaviour>())
            {
                component.enabled = false;
            }
        }
    }

    // 启用指定游戏对象的所有组件
    private void EnableComponents(GameObject obj)
    {
        if (obj != null)
        {
            foreach (Behaviour component in obj.GetComponents<Behaviour>())
            {
                component.enabled = true;
                obj.SetActive(true);
                Debug.Log(obj.name.ToString() + "enabled");
            }
        }
    }

    private void StartGameplay()
    {
        // 启用包含游戏UI（如比分、回合指示）的Panels
        if (Panels != null)
        {
            Panels.SetActive(true);
        }

        // 启用包含Player和AgentController等核心逻辑的游戏对象
        if (Player != null)
        {
            Player.SetActive(true);
        }

        // 启用相机控制器（在服务器的-nographics模式下，这个设置会被忽略，是安全的）
        if (CameraController != null)
        {
            CameraController.enabled = true;
        }

        // 启动棋盘的交互逻辑
        if (BoardController != null)
        {
            BoardController.Idle(false);
        }

        // 最后，禁用包含此脚本和“Start”按钮的UI面板本身
        this.gameObject.SetActive(false);
    }
}

