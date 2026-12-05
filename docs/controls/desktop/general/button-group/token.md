# ButtonGroup Token 设计

## 1. 定位

`ButtonGroupToken` 在 `AtomUI.Desktop.Controls.Arc` 声明为 `sealed partial` 终端 `[ControlDesignToken]`。Arc 取值由 `AtomUI.Desktop.Controls.Themes.Arc` 提供。主题通过 `ButtonGroupTokenResource` 取有效 Own 与 Global Token。[AtomUI 控件 Token 设计规范](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/engineering/development/control-token-guidelines.md)

## 2. Token 分类

| 语义 | Own Token | Arc 中尺寸／小尺寸 |
| --- | --- | --- |
| 外框厚度 | `FrameBorderThickness` | 有效 `LineWidth`，默认 `1` DIP |
| 单段最小高度 | `SegmentMinHeight`、`SegmentMinHeightSM` | `38`／`30` DIP |
| 段内容内边距 | `SegmentPadding`、`SegmentPaddingSM` | 水平 `14`／`12` DIP，垂直 `0` |
| 横向组分隔线端部留空 | `DividerInset`、`DividerInsetSM` | `11`／`9` DIP |
| 纵向组分隔线端部留空 | `VerticalDividerInset` | `10` DIP |
| 高亮内缩 | `HighlightInset` | `3` DIP |
| 高亮表面 | `OutlineHoverColor`、`OutlinePressedColor`、`SolidHoverColor`、`SolidPressedColor` | 描边组用弱化表面与边框混色。实色组将按钮实底与有效前景按 13%／22% 在 Oklab 混合。 |
| 更多操作段最小宽度 | `MenuTriggerMinWidth`、`MenuTriggerMinWidthSM` | `34`／`26` DIP |
| 内容按压缩放 | `ContentPressScale`、`IconPressScale` | `0.97`、`0.9` |
| 禁用反馈 | `GroupDisabledOpacity`、`ItemDisabledOpacity` | `0.52`、`0.48` |
| 淡化与按压回弹 | `FeedbackFadeDuration`、`PressReleaseDuration` | Arc `Instant`、`SnappyVisualDuration` |
| 高亮接管与宽度形变 | `HighlightMoveDuration`、`LabelMorphDuration` | Arc `SnappyVisualDuration`、`MorphVisualDuration` |
| 位移与宽度曲线 | `HighlightMoveEasing`、`LabelMorphEasing` | Arc 已用于终端 Token 的可序列化有限弹簧曲线 |

Arc 标称尺寸使用线上预览的段高，水平单排加上下各 `1` DIP 的默认外框后为 `40`／`32` DIP。段高度从有效的 `ControlHeight` 或 `ControlHeightSM` 扣除两倍 `LineWidth` 和一个 `SizeStep`。段高度明确覆盖时，未显式配置的触发器最小宽度从有效段高度扣一个 `SizeStep`，下限为零。显式值按 AtomUI 的 `IsExplicit` 语义保留。字号、实际内容和布局约束决定最后排列结果。[参考样式](https://uiarc.dev/r/button-group.json) · [Arc 动效参数](../../../../../src/AtomUI.DesignLanguages.Arc/Motion/ArcMotionPresets.cs)

## 3. 控件专项模型中的 Token 使用

| 场景 | 主题取值与有效关系 |
| --- | --- |
| 外框与标签 | 圆角、边框线宽、字号、前景和图标大小读取有效 Global Token。`Outline` 使用容器底色与表面分隔角色。`Solid` 使用 `ColorBgSolid` 与配对的 `ColorTextLightSolid`。 |
| 高亮与分隔 | 组按当前表面计算分隔与填充的有效画刷，按压以同一表面的更深反馈表达。高亮圆角由有效外框圆角扣除边框和 `HighlightInset` 后夹到非负。选中的输入位置和分隔透明度由呈现状态驱动。 |
| 折叠与宽度 | 紧凑图标段以段最小高度作为默认最小宽度。测量器读取实际标签槽和 `SegmentPadding`，已预留标签共用最宽尺寸，标签宽度过渡读取 `LabelMorphDuration` 与 `LabelMorphEasing`。 |
| 输入与菜单动效 | 普通段内容按 `ContentPressScale` 或 `IconPressScale` 缩放。更多操作箭头以同一段几何为锚，菜单使用有效的 `DropdownOpen`／`DropdownClose` Motion Slot。有效动效模式决定空间播放、淡入淡出和直接呈现。 |

## 4. 控件家族影响

`ButtonGroupTheme` 读取终端 Own Token，并通过有效属性向组内 `ButtonGroupItemTheme` 传递段尺寸、内边距和按压参数。子项从当前作用域获得有效字体、图标和颜色。AtomUI `DropdownButton` 与 `MenuFlyout` 的内部呈现沿其自身主题和 Token，组提供段尺寸、触发器外观和放置输入。[实现原理](implementation.md#6-生命周期与模板接入)

## 5. 兼容性要求

Own Token 的名称、值类型、单位、语义和 owner 随控件包公开。移动目标、菜单开关、折叠结果、标签内容及边界矩形属于实例状态。颜色变体和状态组合由当前主题推导。更换语言、应用显式资源或调整桌面尺寸时，通过现有优先级确定有效值，几何和命中共用同一组有效约束。

## 6. 验证策略

分别验证 Arc Light 与 Arc Dark 的有效取值，核对 Arc 两档段高、两种表面对比和分隔位置。对段高、触发器宽度和线宽逐项覆盖，核对显式值与派生值。实测图标居中、预留文本固定宽度、折叠恢复、减少／关闭动效的终态，以及菜单在主题切换后的锚点。[架构设计](overview.md) · [实现原理](implementation.md) · [控件变更记录](changelog.md)
