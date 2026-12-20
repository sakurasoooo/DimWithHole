# DimWithHole

[![License: MITNC-1.0](https://img.shields.io/badge/License-MITNC--1.0-red.svg)](https://github.com/the-shop/mitnc/blob/main/LICENSE)

一个用于Unity UI系统的高级遮罩系统，支持创建带有圆形或矩形镂空区域的半透明遮罩层，通常用于教程引导、UI高亮等场景。

## 功能特性

- 🎯 **圆形镂空遮罩** - 创建圆形透明区域高亮目标UI元素
- 📐 **矩形镂空遮罩** - 创建矩形透明区域高亮目标UI元素
- 🎮 **射线检测过滤** - 自动处理点击事件，确保只有高亮区域可交互
- 📱 **自适应缩放** - 自动适配不同屏幕尺寸和分辨率
- ⚡ **实时更新** - 目标UI元素移动或缩放时自动更新遮罩
- 🎨 **可视化调试** - 编辑器模式下提供Gizmos可视化

## 文件说明

### 核心组件

- **`GuideMask.cs`** - 圆形镂空遮罩组件
- **`GuideMaskRect.cs`** - 矩形镂空遮罩组件

### 着色器文件

- **`DimWithHighlightHole.shader`** - 圆形镂空着色器
- **`DimWithHighlightRectHole.shader`** - 矩形镂空着色器

## 快速开始

### 1. 圆形镂空遮罩

```csharp
// 1. 在Canvas下创建一个Image作为遮罩层
// 2. 将GuideMask组件添加到该Image上
// 3. 将着色器DimWithHighlightHole应用到Image的Material上

// 代码中设置目标
GuideMask guideMask = GetComponent<GuideMask>();
guideMask.SetGuideTarget(targetRectTransform);
```

#### 参数配置
- **Target Rect Transform**: 需要高亮的目标UI元素
- **Radius Scale**: 半径缩放系数 (0.1-2.0)，用于调整镂空区域大小

### 2. 矩形镂空遮罩

```csharp
// 1. 在Canvas下创建一个Image作为遮罩层
// 2. 将GuideMaskRect组件添加到该Image上
// 3. 将着色器DimWithHighlightRectHole应用到Image的Material上

// 代码中设置目标
GuideMaskRect guideMask = GetComponent<GuideMaskRect>();
guideMask.SetGuideTarget(targetRectTransform);
```

#### 参数配置
- **Target Rect Transform**: 需要高亮的目标UI元素
- **Highlight Rect Transform**: 可选的高亮边框UI元素
- **Highlight Size Offset**: 高亮边框的尺寸偏移
- **Scale**: 缩放系数 (0.1-2.0)，用于调整镂空矩形区域大小

## 使用场景

### 新手教程引导
```csharp
public class TutorialManager : MonoBehaviour
{
    [SerializeField] private GuideMask guideMask;
    [SerializeField] private RectTransform[] tutorialSteps;
    
    public void ShowStep(int stepIndex)
    {
        if (stepIndex < tutorialSteps.Length)
        {
            guideMask.SetGuideTarget(tutorialSteps[stepIndex]);
        }
    }
}
```

### UI功能高亮
```csharp
public class FeatureHighlight : MonoBehaviour
{
    [SerializeField] private GuideMaskRect rectMask;
    
    public void HighlightButton(Button targetButton)
    {
        rectMask.SetGuideTarget(targetButton.GetComponent<RectTransform>());
    }
}
```

## 技术细节

### 坐标转换
- 自动处理世界坐标到局部坐标的转换
- UV坐标标准化确保着色器正确渲染
- 支持不同Canvas缩放模式

### 性能优化
- 仅在目标位置或尺寸变化时更新材质参数
- 使用`hasChanged`标志避免不必要的计算
- 编辑器模式下支持实时预览

### 射线检测
实现了`ICanvasRaycastFilter`接口，确保：
- 镂空区域内的UI元素可以正常接收点击事件
- 遮罩区域阻止点击穿透到下层UI

## 着色器参数

### 圆形镂空着色器
- `_Color`: 遮罩颜色和透明度
- `_Center`: 镂空中心点(UV坐标)
- `_Radius`: 镂空半径
- `_Aspect`: 宽高比校正

### 矩形镂空着色器
- `_Color`: 遮罩颜色和透明度
- `_Rect`: 镂空矩形边界(left, bottom, right, top)

## 注意事项

1. **材质设置**: 确保Image组件使用了正确的着色器材质
2. **渲染队列**: 着色器使用Transparent队列，确保正确的渲染顺序
3. **Canvas设置**: 推荐使用Screen Space - Overlay或Screen Space - Camera模式
4. **性能考虑**: 大量动态更新时建议缓存计算结果

## 调试工具

在编辑器中选中带有遮罩组件的对象时，会显示Gizmos可视化：
- **绿色边框**: 目标UI元素的实际边界
- **红色区域**: 计算出的镂空区域

## 兼容性

- Unity 2019.4 LTS 及以上版本
- 支持所有平台
- 兼容UGUI系统

## 示例用法

详细的使用示例和最佳实践请参考项目中的示例场景。

---

🎮 **Happy Coding!** 如有问题或建议，欢迎提交Issue。
