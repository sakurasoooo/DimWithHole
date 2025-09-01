using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class GuideMaskRect : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] public RectTransform targetRectTransform; // 需要镂空的目标UI区域
    [SerializeField] private RectTransform highlightRectTransform;
    [SerializeField] private Vector2 highlightSizeOffset; // 高亮区域基础缩放系数，确保与目标一致
    [SerializeField] [Range(0.1f, 2f)] public float scale = 1.2f; // 缩放系数，用于微调镂空矩形区域大小

    private RectTransform myRect;
    private Image myImage;
    private Vector2 lastSize;
    private Material mat;
    private Vector4 holeLocal; // 存储镂空区域在局部空间的 minX, minY, maxX, maxY 用于Gizmos绘制

    private void Awake()
    {
        myRect = GetComponent<RectTransform>();
        myImage = GetComponent<Image>();
        if (myImage != null)
        {
            mat = myImage.material;
        }
        UpdateHole();
    }

    private void OnValidate()
    {
        if (myRect == null) myRect = GetComponent<RectTransform>();
        if (myImage == null) myImage = GetComponent<Image>();
        if (myImage != null && mat == null)
        {
            mat = myImage.material;
        }
        UpdateHole();
    }

    private void Update()
    {
        if (myRect.rect.size != lastSize)
        {
            lastSize = myRect.rect.size;
            UpdateHole();
        }
        
        // 如果目标移动或缩放，也需要更新
        if (targetRectTransform != null && 
            (targetRectTransform.hasChanged || myRect.hasChanged))
        {
            UpdateHole();
            targetRectTransform.hasChanged = false;
            myRect.hasChanged = false;
        }
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (targetRectTransform == null) return true;

        if (RectTransformUtility.RectangleContainsScreenPoint(targetRectTransform, screenPoint, eventCamera))
        {
            return false;
        }

        return true;
    }

    public void SetGuideTarget(RectTransform target)
    {
        targetRectTransform = target;
        UpdateHole();
    }

    private void UpdateHole()
    {
        if (targetRectTransform == null || myImage == null || mat == null) return;

        // 计算目标在遮罩局部空间中的边界
        Vector3[] targetCorners = new Vector3[4];
        targetRectTransform.GetWorldCorners(targetCorners);
        
        // 将目标角点转换到遮罩的局部空间
        for (int i = 0; i < 4; i++)
        {
            targetCorners[i] = myRect.InverseTransformPoint(targetCorners[i]);
        }

        // 计算目标在遮罩局部空间中的边界框
        float minX = Mathf.Min(targetCorners[0].x, targetCorners[1].x, targetCorners[2].x, targetCorners[3].x);
        float maxX = Mathf.Max(targetCorners[0].x, targetCorners[1].x, targetCorners[2].x, targetCorners[3].x);
        float minY = Mathf.Min(targetCorners[0].y, targetCorners[1].y, targetCorners[2].y, targetCorners[3].y);
        float maxY = Mathf.Max(targetCorners[0].y, targetCorners[1].y, targetCorners[2].y, targetCorners[3].y);

        // 应用缩放系数扩展镂空区域
        float targetWidthLocal = maxX - minX;
        float targetHeightLocal = maxY - minY;
        float extraW = targetWidthLocal * (scale - 1f);
        float extraH = targetHeightLocal * (scale - 1f);
        minX -= extraW / 2f;
        maxX += extraW / 2f;
        minY -= extraH / 2f;
        maxY += extraH / 2f;

        // 存储局部空间的镂空边界用于Gizmos
        holeLocal = new Vector4(minX, minY, maxX, maxY);

        // 归一化到UV坐标 [0,1]
        Rect maskRect = myRect.rect;
        float leftUV = (minX - maskRect.xMin) / maskRect.width;
        float rightUV = (maxX - maskRect.xMin) / maskRect.width;
        float bottomUV = (minY - maskRect.yMin) / maskRect.height;
        float topUV = (maxY - maskRect.yMin) / maskRect.height;

        mat.SetVector("_Rect", new Vector4(leftUV, bottomUV, rightUV, topUV));

        // 更新高亮矩形以匹配镂空区域
        if (highlightRectTransform != null)
        {
            float centerX = (minX + maxX) * 0.5f;
            float centerY = (minY + maxY) * 0.5f;
            Vector3 centerWorld = myRect.TransformPoint(new Vector3(centerX, centerY, 0));
            highlightRectTransform.position = centerWorld;

            float holeWidthLocal = maxX - minX;
            float holeHeightLocal = maxY - minY;
            float worldWidth = holeWidthLocal * Mathf.Abs(myRect.lossyScale.x);
            float worldHeight = holeHeightLocal * Mathf.Abs(myRect.lossyScale.y);

            Vector3 hlLossyScale = highlightRectTransform.lossyScale;
            float hlScaleX = Mathf.Abs(hlLossyScale.x);
            float hlScaleY = Mathf.Abs(hlLossyScale.y);

            Vector2 baseSizeDelta = new Vector2(worldWidth / hlScaleX, worldHeight / hlScaleY);
            highlightRectTransform.sizeDelta = baseSizeDelta + highlightSizeOffset;
        }
    }

    // 辅助方法：在编辑器中可视化镂空区域
    private void OnDrawGizmosSelected()
    {
        if (targetRectTransform == null || myRect == null) return;

        // 绘制目标矩形边框（绿色）
        Vector3[] targetCorners = new Vector3[4];
        targetRectTransform.GetWorldCorners(targetCorners);
        
        Gizmos.color = Color.green;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(targetCorners[i], targetCorners[(i + 1) % 4]);
        }

        // 绘制扩展后的镂空矩形边框（红色）
        Vector3[] holeCorners = new Vector3[4];
        holeCorners[0] = myRect.TransformPoint(new Vector3(holeLocal.x, holeLocal.y, 0));
        holeCorners[1] = myRect.TransformPoint(new Vector3(holeLocal.z, holeLocal.y, 0));
        holeCorners[2] = myRect.TransformPoint(new Vector3(holeLocal.z, holeLocal.w, 0));
        holeCorners[3] = myRect.TransformPoint(new Vector3(holeLocal.x, holeLocal.w, 0));
        
        Gizmos.color = Color.red;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(holeCorners[i], holeCorners[(i + 1) % 4]);
        }
    }
}