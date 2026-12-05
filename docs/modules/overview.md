# Arc 子模块设计

**待评审 · 2026-11-30**　[总体架构](../architecture/overview.md)

下表索引各工程的职责和设计。动效、字体和图标是跨工程专题，分别定义执行契约与资源消费方式。

| 工程或专题 | 实现时查阅的内容 |
| --- | --- |
| [设计语言核心](design-language/design.md) | 语言身份、种子、调色板、全局求值和注册 |
| [Arc 专有控件](arc-controls/design.md) | ActionButton 的共用契约、终端模板、Arc 取值及使用入口 |
| [桌面通用控件文档](../controls/desktop/general/overview.md) | ButtonGroup 的架构、实现原理、Semantic Part 和 Token |
| [共用控件主题](controls-themes/design.md) | Avatar 与 Icon 取值、抽象 Skeleton 层的复用方式 |
| [桌面控件主题](desktop-controls-themes/design.md) | 语言级 ControlTheme、Button 部件、加载与交互契约 |
| [ColorPicker 主题](colorpicker-themes/design.md) | 触发器、编辑面板、颜色草稿与提交、弹层形变 |
| [DataGrid 主题](datagrid-themes/design.md) | 表头与行角色、排序与选中、虚拟化和滚动 |
| [Gallery 页面](gallery/design.md) | Arc 页面到桌面案例的映射、示例数据和可复制代码 |
| [Gallery 桌面宿主](gallery-desktop/design.md) | 字体、平台、语言和控件包启动顺序，原生服务边界 |
| [主题与 Gallery 测试](tests/design.md) | 原始操作序列、证据采集、测试层与交付边界 |
| [动效实现设计](motion/design.md) | 动效选路、时间参数、播放目标、接管与释放、框架扩展实验 |
| [字体与排版](fonts/design.md) | 已引用的 Inter，Geist 展示字体方案，等宽字体、CJK 与分发 |
| [图标资产](icons/design.md) | 静态图标、内联图形与形变来源，主题着色、署名和语义 |

阅读「保存草稿」案例时，先查桌面主题文档确定实际视觉树，再查动效文档确定每条轨迹的所有者，最后按测试文档执行同一条输入序列。更新参考版本时，在总体架构登记版本，在拥有该设计值的专题更新决策。
