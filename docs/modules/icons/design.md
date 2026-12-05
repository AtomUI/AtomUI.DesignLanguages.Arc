# 图标资源与形变

**消费模块**　[共用主题](../controls-themes/design.md) · [桌面主题](../desktop-controls-themes/design.md) · [子模块索引](../overview.md)

Arc 注册组件使用 Lucide，也有组件内自绘的矢量图形。基础 Button 接收调用方的图标；Button group 自身导入菜单箭头；Icon morph 以独立 SVG 图元表达可逆状态。首版按实际示例列出资产清单，当前八工程中没有独立 Arc 图标包。[Arc 包依赖](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/package.json) · [按钮组源码](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button-group/button-group.tsx) · [Icon morph 源码](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/icon-morph/icon-morph.tsx)

| 类别 | 所有者与实现 |
| --- | --- |
| 操作语义图标 | Gallery 案例声明添加、继续、复制、成功、菜单、缩放等用途；以参考图形或几何相符的已有 AtomUI 图标传给标准控件。记录对应源名称、坐标系、实际描边和差异。 |
| 模板固有图标 | 模板消费已导出的图标资源或现有 presenter，按当前前景、禁用和悬停状态着色。用户设置的 Icon、画刷与尺寸按既有优先级生效。 |
| 状态形变 | 例如菜单转关闭，参考图元分别旋转、中线收缩，状态可在运动中反转。先保留路径拓扑、线帽和支点，再决定使用独立绘制部件或离散交叉淡化。若采用交叉淡化，案例明确呈现方式。 |

Icon morph 参考框为 24 × 24，默认描边 1.75，线帽及连接为圆形；其他图标按各自源文件取值。按控件的有效字号和图标尺寸缩放，按 DPR 在真实大小检查，不给所有线条统一套用半像素偏移。图标装饰不进入 Tab 序列；纯图标按钮由按钮提供可访问名称，状态切换时能读到当前动作。

### 分发与验证

`AtomUI.Controls.Themes.Arc` 对外提供 `ArcIcons`，每次调用都创建可分配给 `Button.Icon` 或 `IconButton.Icon` 的标准 `PathIcon`。路径在 24 × 24 的模板空间中绘制，标准 `IconPresenter` 提供状态和实例画刷。纯图标按钮通过 `AutomationProperties.SetName` 设置与当前动作一致的名称。

| ArcIcons | 来源 | 24 × 24 坐标内描边 |
| --- | --- | --- |
| `Add()` | Lucide 1.47.0 的 [plus](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/plus.svg)，含 Feather 归属 | 2，圆端和圆角连接 |
| `Forward()` | Lucide 1.47.0 的 [arrow-right](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/arrow-right.svg)，含 Feather 归属 | 2，圆端和圆角连接 |
| `Copy()` | Lucide 1.47.0 的 [copy](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/copy.svg) | 使用 Arc Copy button 的 1.75 描边 |
| `Success()` | [Arc Copy button](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/copy-button/copy-button.tsx) 的 DrawnCheck 终态 | 1.75，圆端和圆角连接 |
| `MenuChevron()` | Lucide 1.47.0 的 [chevron-down](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/chevron-down.svg)，含 Feather 归属 | 使用 Arc Button group 的 1.75 描边 |
| `Link()`、`Duplicate()`、`Archive()`、`RestoreArchive()` | Lucide 1.47.0 的 [link](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/link.svg)、[copy-plus](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/copy-plus.svg)、[archive](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/archive.svg) 和 [archive-restore](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/archive-restore.svg) | 1.75，圆端和圆角连接 |
| `Minus()`、`Save()`、`Preview()`、`Edit()` | Lucide 1.47.0 的 [minus](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/minus.svg)、[save](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/save.svg)、[eye](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/eye.svg) 和 [pencil](https://github.com/lucide-icons/lucide/blob/1.47.0/icons/pencil.svg) | 1.75，圆端和圆角连接 |

共用主题包携带 Lucide ISC、随 Lucide 保留的 Feather MIT 和 arc-library MIT 原文。标准 AtomUI 控件自带的既有图标继续由其原包提供。后续引入的图形按对应源名称登记。复制成功的描边动画与菜单图标翻转由各自场景实现。[Lucide 1.47.0 许可](https://github.com/lucide-icons/lucide/blob/1.47.0/LICENSE) · [arc-library 许可](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/LICENSE)

先对照「添加、继续、复制、成功、菜单箭头」在浅深色、左右图标位置和禁用态下的实际外观。形变另测开始、半途反向、终态与减少动效；静态图标相似度和动画轨迹分别记录。[动效实现](../motion/design.md)
