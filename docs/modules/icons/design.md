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

若示例使用已有 AtomUI 图标包，记录实际图标 ID 及其来源。若转录上游几何，将文件来源、版本与许可归入资产清单。Lucide 的许可页同时列出了源自 Feather 的图形及其 MIT 声明；复用 Arc 自绘路径时关联 arc-library 的 MIT 声明。确定实际分发集合后，再决定是否提取为独立 NuGet 资源包。[Lucide 许可](https://lucide.dev/license) · [arc-library 许可](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/LICENSE)

先对照「添加、继续、复制、成功、菜单箭头」在浅深色、左右图标位置和禁用态下的实际外观。形变另测开始、半途反向、终态与减少动效；静态图标相似度和动画轨迹分别记录。[动效实现](../motion/design.md)
