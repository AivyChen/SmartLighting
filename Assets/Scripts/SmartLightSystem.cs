using UnityEngine;
using System.Collections;
using System;

public class SmartLightSystem : MonoBehaviour
{
    // 组件引用
     Light light;
     SphereCollider detectionRange; // 感知范围碰撞体
     AudioSource audioSource;

    // 感知层数据
     bool isPersonInRange; // 人物是否在范围内
     float distanceToPerson; // 灯与人物的距离
     CharacterStateProvider.Posture personPosture; // 人物姿态

    // 配置参数（可在Inspector调节）
    public float maxDetectionRange = 5; // 最大检测范围
    public float minBrightness = 5; // 最小亮度（有人时）
    public float maxBrightness = 10; // 最大亮度
    public float minColorTemp = 2000; // 暖色
    public float maxColorTemp = 8000; // 冷色

    public AudioClip enterRangeSound; // 进入范围提示音

    // 人物状态提供者（拖拽角色模型到此处）
    public CharacterStateProvider characterState;

     void Start()
    {
        // 初始化组件
        light = GetComponent<Light>();
        detectionRange = GetComponent<SphereCollider>();
        audioSource = GetComponent<AudioSource>();

        // 初始化检测范围
        detectionRange.radius = maxDetectionRange - 2;
        light.range = maxDetectionRange; // 灯光范围与检测范围一致

        // 初始关闭灯光
        light.intensity = 0;
    }

    // 感知层：检测人物是否进入/离开范围
     void OnTriggerEnter(Collider other)
    {
        if (other.name.Contains("body_root_1") && other.TryGetComponent<CharacterStateProvider>(out var provider))
        {
            print(other.name + "进入");
            isPersonInRange = true;
            characterState = provider;
            PlaySound(enterRangeSound);
        }
    }

     void OnTriggerExit(Collider other)
    {
        print(other.name + "退出");
        if (other.name.Contains("body_root_1") && other.TryGetComponent<CharacterStateProvider>(out var provider))
        {
            isPersonInRange = false;
            PlaySound(enterRangeSound);
        }
    }

    // 每帧更新感知数据
     void Update()
    {
        if (isPersonInRange)
        {
            // 更新距离（感知层）
            distanceToPerson = Vector3.Distance(transform.position, characterState.GetPosition());
            distanceToPerson = distanceToPerson < 10 ? distanceToPerson : maxDetectionRange;

            // 更新人物姿态（感知层）
            personPosture = characterState.CurrentPosture;
        }
        // 平滑调节灯光
        StartCoroutine(AdjustLightSmoothly());
    }

    // 决策层：根据感知数据计算目标亮度和色温
     (float targetBrightness, float targetColorTemp) DecideLightParameters()
    {
        if (!isPersonInRange)
        {
            // 无人时关闭灯光
            return (0, light.colorTemperature);
        }

        // 1. 计算目标亮度：距离越近越暗（反比关系）
        float brightnessRatio = 1 - (distanceToPerson / maxDetectionRange); // 0~1
        float targetBrightness = Mathf.Lerp(minBrightness, maxBrightness, brightnessRatio);

        // 2. 计算目标色温：根据姿态调整
        float targetColorTemp = personPosture switch
        {
            CharacterStateProvider.Posture.Lying => minColorTemp, // 最暖
            CharacterStateProvider.Posture.Sitting => Mathf.Lerp(minColorTemp, maxColorTemp, 0.2f), // 较暖
            CharacterStateProvider.Posture.Standing => Mathf.Lerp(minColorTemp, maxColorTemp, 0.8f), // 较冷
            CharacterStateProvider.Posture.Running => maxColorTemp, // 最冷
            _ => light.colorTemperature
        };
        return (targetBrightness, targetColorTemp);
    }

    // 响应层：平滑调节灯光（避免突变）
     IEnumerator AdjustLightSmoothly()
    {
        var (targetBrightness, targetColorTemp) = DecideLightParameters();
        float duration = 0.3f; // 调节过渡时间
        float elapsed = 0;

        // 记录当前状态，用于插值
        float startBrightness = light.intensity;
        float startColorTemp = light.colorTemperature;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // 平滑过渡亮度和色温
            light.intensity = Mathf.Lerp(startBrightness, targetBrightness, t);
            light.colorTemperature = Mathf.Lerp(startColorTemp, targetColorTemp, t);

            yield return null;
        }
    }

    // 播放音效（响应层）
     void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}