using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class GuideMask : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] public RectTransform targetRectTransform; // 需要镂空的目标UI区域
    [SerializeField] [Range(0.1f, 2f)] public float radiusScale = 1.2f; // 半径缩放系数，用于微调镂空区域大小

    private RectTransform myRect;
    private Image myImage;
    private Vector2 lastSize;
    private Material mat;
    private float currentRadius; // 存储当前半径值用于Gizmos绘制
    private Vector2 centerLocal; // 存储中心点在局部空间的值用于Gizmos绘制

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

        // 计算中心点（在遮罩局部空间）
        Vector2 centerLocalTemp = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
        centerLocal = centerLocalTemp;
        
        // 归一化到UV坐标 [0,1]
        Rect maskRect = myRect.rect;
        Vector2 centerUV = new Vector2(
            (centerLocalTemp.x - maskRect.xMin) / maskRect.width,
            (centerLocalTemp.y - maskRect.yMin) / maskRect.height
        );

        mat.SetVector("_Center", new Vector4(centerUV.x, centerUV.y, 0, 0));

        // 计算半径（使用目标的对角线长度的一半）
        float targetWidthLocal = maxX - minX;
        float targetHeightLocal = maxY - minY;
        
        // 转换为UV空间的大小
        float targetWidthUV = targetWidthLocal / maskRect.width;
        float targetHeightUV = targetHeightLocal / maskRect.height;
        
        // 计算对角线的一半作为基础半径，并应用缩放系数
        float baseRadius = Mathf.Sqrt(targetWidthUV * targetWidthUV + targetHeightUV * targetHeightUV) * 0.5f;
        currentRadius = baseRadius * radiusScale; // 存储到成员变量中
        
        mat.SetFloat("_Radius", currentRadius);

        // 计算正确的宽高比（遮罩的宽高比）
        float aspect = maskRect.width / maskRect.height;
        mat.SetFloat("_Aspect", aspect);

        // Debug.Log($"Center: {centerUV}, Radius: {currentRadius}, Aspect: {aspect}");
    }

    // 辅助方法：在编辑器中可视化镂空区域
    private void OnDrawGizmosSelected()
    {
        if (targetRectTransform == null || myRect == null) return;

        // 绘制目标矩形边框
        Vector3[] targetCorners = new Vector3[4];
        targetRectTransform.GetWorldCorners(targetCorners);
        
        Gizmos.color = Color.green;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(targetCorners[i], targetCorners[(i + 1) % 4]);
        }

        // 绘制计算出的圆形区域（近似）
        Vector3[] maskCorners = new Vector3[4];
        myRect.GetWorldCorners(maskCorners);
        
        // 计算镂空中心的的世界坐标
        Vector3 centerWorld = myRect.TransformPoint(new Vector3(centerLocal.x, centerLocal.y, 0));
        
        // 计算世界空间的缩放因子
        float worldWidth = Vector3.Distance(maskCorners[0], maskCorners[1]);
        float worldHeight = Vector3.Distance(maskCorners[0], maskCorners[3]);
        float scaleX = (myRect.rect.width != 0) ? worldWidth / myRect.rect.width : 1f;
        float scaleY = (myRect.rect.height != 0) ? worldHeight / myRect.rect.height : 1f;
        float avgScale = (scaleX + scaleY) / 2f;
        
        // 计算世界空间半径（基于高度并应用平均缩放）
        float localRadius = currentRadius * myRect.rect.height;
        float worldRadius = localRadius * avgScale;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(centerWorld, worldRadius);
    }
}