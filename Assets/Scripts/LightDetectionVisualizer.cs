using UnityEngine;
using VolumetricLines;

[RequireComponent(typeof(SmartLightSystem))]
public class LightDetectionVisualizer : MonoBehaviour
{
    // 引用智能灯光系统
    private SmartLightSystem _smartLight;

    // 体积线条组件（用于运行时可视化）
    private VolumetricLineStripBehavior _volumetricLine;

    // 配置参数（可在Inspector调整）
    [Header("可视化设置")]
    public bool drawGizmoInEditor = true; // 编辑模式下是否显示Gizmo
    public bool drawVolumetricLineInPlayMode = true; // 运行时是否显示体积线条
    public Color gizmoColor = Color.yellow; // Gizmo颜色
    public Color lineColor = new Color(1, 1, 0, 0.8f); // 体积线条颜色
    public float lineWidth = 0.1f; // 体积线条宽度
    public int segments = 32; // 圆形细分段数（越多越平滑）

    private void Awake()
    {
        // 获取智能灯光系统组件
        _smartLight = GetComponent<SmartLightSystem>();

        // 初始化体积线条（如果需要运行时显示）
        if (drawVolumetricLineInPlayMode)
        {
            _volumetricLine = gameObject.AddComponent<VolumetricLineStripBehavior>();
            // 假设你有一个体积线条材质，若无则需创建并赋值
            _volumetricLine.TemplateMaterial = Resources.Load<Material>("VolumetricLineMaterial");
            _volumetricLine.LineColor = lineColor;
            _volumetricLine.LineWidth = lineWidth;
        }
    }

    private void Update()
    {
        // 运行时更新体积线条（检测范围变化时同步更新）
        if (drawVolumetricLineInPlayMode && _volumetricLine != null)
        {
            UpdateDetectionRangeLine();
        }
    }

    // 更新检测范围的体积线条（绘制一个圆形边界）
    private void UpdateDetectionRangeLine()
    {
        float radius = _smartLight.maxDetectionRange;
        Vector3[] vertices = new Vector3[segments + 1];

        // 生成圆形的顶点（在灯光所在平面，假设Y轴为高度）
        for (int i = 0; i < segments; i++)
        {
            float angle = (i * 2 * Mathf.PI) / segments;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            // 顶点位置：以灯光为中心，在同一高度（Y轴与灯光一致）
            vertices[i] = new Vector3(x, 0, z); // 局部坐标，相对于灯光位置
        }
        vertices[segments] = vertices[0]; // 闭合圆形

        // 更新体积线条的顶点
        _volumetricLine.UpdateLineVertices(vertices);
    }

    // 编辑模式下绘制Gizmo
    private void OnDrawGizmos()
    {
        if (!drawGizmoInEditor) return;

        // 获取智能灯光系统（编辑模式下可能需要手动获取）
        if (_smartLight == null)
            _smartLight = GetComponent<SmartLightSystem>();

        if (_smartLight != null)
        {
            Gizmos.color = gizmoColor;
            // 绘制检测范围的球体线框（3D效果）
            Gizmos.DrawWireSphere(transform.position, _smartLight.maxDetectionRange);

            // 替代DrawWireDisc：手动绘制平面圆形线框（解决旧版本Unity不支持的问题）
            DrawWireCircle(transform.position, Vector3.up, _smartLight.maxDetectionRange, segments);
        }
    }

    // 手动绘制平面圆形线框（替代Gizmos.DrawWireDisc）
    private void DrawWireCircle(Vector3 center, Vector3 normal, float radius, int segments)
    {
        // 计算圆形所在平面的两个正交向量（用于生成圆的顶点）
        Vector3 forward = Vector3.forward;
        if (Mathf.Abs(Vector3.Dot(normal, forward)) > 0.99f)
        {
            forward = Vector3.right; // 避免与法线平行
        }
        Vector3 right = Vector3.Cross(normal, forward).normalized;
        forward = Vector3.Cross(right, normal).normalized;

        // 绘制线段组成圆形
        Vector3 prevPoint = center + right * radius;
        for (int i = 1; i <= segments; i++)
        {
            float angle = (i * 2 * Mathf.PI) / segments;
            Vector3 currentPoint = center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * radius;
            Gizmos.DrawLine(prevPoint, currentPoint);
            prevPoint = currentPoint;
        }
    }
}