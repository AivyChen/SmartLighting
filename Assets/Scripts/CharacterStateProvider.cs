using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 扩展角色控制器，供灯光系统获取状态
public class CharacterStateProvider : MonoBehaviour
{
    private character_Ctrl _charCtrl;
    private Animator _animator;

    // 人物当前姿态（通过动画状态判断）
    public enum Posture { Standing, Sitting, Lying, Running }
    public Posture CurrentPosture { get; private set; }

    private void Awake()
    {
        _charCtrl = GetComponent<character_Ctrl>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // 通过动画状态判断姿态
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("lying"))
            CurrentPosture = Posture.Lying;
        else if (_animator.GetCurrentAnimatorStateInfo(0).IsName("sitting+idle") ||
                 _animator.GetCurrentAnimatorStateInfo(0).IsName("sitting+hand_up"))
            CurrentPosture = Posture.Sitting;
        else
            CurrentPosture = Posture.Standing;
    }

    // 获取人物世界位置
    public Vector3 GetPosition() => transform.position;
}