using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectionPointer : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform cameraTransform; // 摄像机的Transform
    void Update()
    {
        // 使指示器始终面向摄像机
        transform.LookAt(transform.position + cameraTransform.rotation * Vector3.forward, cameraTransform.rotation * Vector3.up);
        /*// 获取摄像机的旋转
        Quaternion cameraRotation = cameraTransform.transform.rotation;

        // 更新指示器的旋转，使其始终指向世界坐标轴
        // 我们需要反转摄像机的旋转，因为指示器需要相对于摄像机旋转
        transform.rotation = Quaternion.Inverse(cameraRotation);*/
    }
}
