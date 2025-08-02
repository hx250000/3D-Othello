
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // 引入UI命名空间以使用Dropdown
using TMPro;
public class Settings : MonoBehaviour
{
    public Board3DController board3DController;
    public Player player;
    public TMP_Dropdown spaceDropdown; // 引用Dropdown组件
    public TMP_Dropdown boardSizeDropdown;
    public TMP_Dropdown AILevelDropdown;
    public MessageBox messageBox;
    public Toggle useCaptureEffectToggle;
    public Toggle useSoundEffectToggle;
    // Start is called before the first frame update
    void Start()
    {
        // 初始化Dropdown选项
        InitializeDropdown();
    }

    // 初始化Dropdown选项
    void InitializeDropdown()
    {
        List<string> space_options = new List<string>() { "2.0", "2.5", "3.0", "4.0", "5.0" };
        spaceDropdown.ClearOptions();
        spaceDropdown.AddOptions(space_options);
        List<string> boardsize_options = new List<string>() { "3", "4", "5", "6", "7" };
        boardSizeDropdown.ClearOptions();
        boardSizeDropdown.AddOptions(boardsize_options);
        List<string> AILevel_options = new List<string>() { "Easy",  "Hard" };
        AILevelDropdown.ClearOptions();
        AILevelDropdown.AddOptions(AILevel_options);
    }

    // 当Dropdown值改变时调用此方法
    public void OnSpaceValueChanged(int index)
    {
        switch (index)
        {
            case 0:
                board3DController.scatteredSpace = 2.0f;
                Debug.Log("case0");
                break;
            case 1:
                board3DController.scatteredSpace = 2.5f;
                Debug.Log("case1");
                break;
            case 2:
                board3DController.scatteredSpace= 3.0f;
                Debug.Log("case2");
                break;
            case 3:
                board3DController.scatteredSpace= 4.0f;
                Debug.Log("case3");
                break;
            case 4:
                board3DController.scatteredSpace = 5.0f;
                Debug.Log("case4");
                break;
            default:
                Debug.LogError("Invalid index for spaceDropdown");
                break;
        }
    }

    public void OnSizeValueChanged(int index)
    {
        switch (index)
        {
            case 0:
                board3DController.boardSize = 3;
                Debug.Log("case0");
                break;
            case 1:
                board3DController.boardSize = 4;
                Debug.Log("case1");
                break;
            case 2:
                board3DController.boardSize = 5;
                Debug.Log("case2");
                break;
            case 3:
                board3DController.boardSize = 6;
                Debug.Log("case3");
                break;
            case 4:
                board3DController.boardSize = 7;
                Debug.Log("case4");
                break;
            default:
                Debug.LogError("Invalid index for spaceDropdown");
                break;
        }
        board3DController.RegenerateBoard();
        player.ResetPlayer();
    }

    public void OnAILevelValueChanged(int index)
    {
        AgentController agentController = player.GetComponent<AgentController>();
        switch (index)
        {
            case 0:
                agentController.ChangeLevelOfAgent(0);
                Debug.Log("case0");
                break;
            case 1:
                agentController.ChangeLevelOfAgent(1);
                Debug.Log("case1");
                break;
            default:
                Debug.LogError("Invalid index for spaceDropdown");
                break;
        }
    }

    public void OnTutorialButtonClicked()
    {
        messageBox.ShowMessageBox("LeftMouseButton(with control): place a piece(show layer of the unit)\n" +
            "RightMouseButton: reset board\n" +
            "MiddleMouseButton: scatter\\rearrange board\n" +
            "Hold the left mouse button to change view,scroll to zoom");
    }

    public void OnInfoButtonClicked()
    {
        messageBox.ShowMessageBox("开发团队(浙江工商大学):\n" +
            "功能设计,界面设计:阎瑞泽\n" +
            "算法设计,程序设计:吴兆恒\n" +
            "项目管理,开发指导:阮正森\n" +
            "模型设计,资产管理:曾文龙");
    }

    public void OnCaptureEffectToggle()
    {
        player.GetComponent<ArtEffects>().useCaptureEffect = useCaptureEffectToggle.isOn;
    }

    public void OnSoundEffectToggle()
    {
        player.GetComponent<ArtEffects>().useSoundEffect = useSoundEffectToggle.isOn;
    }

    public void Quit()
    {
        Application.Quit();
    }
}

