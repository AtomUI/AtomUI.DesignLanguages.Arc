# ButtonGroup 桌面版架构设计

PC ButtonGroup 由桌面控件包交付。共用工程持有操作与布局契约，终端决定尺寸、输入与菜单呈现。

## 1. 控件定位

`ButtonGroup` 在同一表面内排列作用于同一对象的一组独立操作。每个 `ButtonGroupItem` 是可独立聚焦和激活的按钮或链接。末尾的更多操作入口可承载次要命令。组内高亮表示输入所在位置，业务状态由各项绑定的数据和命令持有。[Arc Button group](https://uiarc.dev/components/button-group)

## 2. 设计语言

`Outline` 使用容器表面和细边框，`Solid` 使用 Arc 主动作的实底与配对前景。两种变体共享接合几何、细分隔线和唯一高亮。点击只反馈当前段，菜单入口保持锚点稳定。换词后的确认通过可见标签、图标和可访问播报表达。

## 3. API 与契约模型

桌面控件由 `AtomUI.Desktop.Controls.Arc` 提供，AXAML 命名空间为 `https://atomui.net`。共享契约位于 `AtomUI.Controls.Arc`。

| 契约 | 属性与默认值 | 行为 |
| --- | --- | --- |
| 项集合 | 继承 `Items`、`ItemsSource`、`ItemTemplate` 和 `ItemContainerTheme` | 支持直接声明 `ButtonGroupItem` 或由数据生成容器。数据项内容由 `ItemTemplate` 呈现，容器的标签、图标与命令可通过 `ItemContainerTheme` 绑定。 |
| 组外观 | `Orientation=Horizontal`，`Variant=Outline`，`CollapseLabels=true` | `Variant` 类型为 `ButtonGroupVariant`。折叠适用于横向组内有图标、以标签呈现且未显式设为纯图标的项。 |
| 桌面尺寸 | `SizeType=Middle`，`ButtonGroupSizeType` 提供 `Small`、`Middle` | 档位由桌面终端映射到有效 Token。显式宽高与字体仍按 Avalonia 布局和属性优先级求值。 |
| 桌面动效 | `IsMotionEnabled` 取有效 `EnableMotion`，`IsReducedMotion=false` | Arc 作用域将动效偏好投射到两个开关，应用可给控件设置显式值。 |
| 文案与内容 | `Label` 默认为空，`Icon`、`ReservedLabels`、`Content` 默认为 `null`，`IsIconOnly=false` | `Content` 可替代可见标签，例如缩放读数。`ReservedLabels` 与当前标签一起参与自然宽度测量。纯图标段、折叠段和自定义内容仍用 `Label` 命名。纯图标段需要有效图标，缺少图标时使用标签。 |
| 激活 | 继承 `Click`、`Command`、`CommandParameter` 和 `IsEnabled`。`NavigateUri=null`，`IsActionEnabled=true` | 标准按钮触发 `Click` 并按框架规则执行命令。只配置 `NavigateUri` 时使用链接语义，Enter 可跟随链接。命令与 URI 同时存在时，命令优先。`IsActionEnabled=false` 保留可达的焦点，禁止执行。 |
| 更多操作 | `MoreActions` 为 `IEnumerable<ButtonGroupAction>?`，默认为 `null`。`MoreActionsLabel` 默认为 `null`，由控件本地化名称补齐 | `ButtonGroupAction` 承载 `Label`、`Icon`、`Command`、`CommandParameter`、`NavigateUri`、`IsEnabled` 和 `IsDanger`。动作集支持绑定，动态更新经可观察集合和项属性通知。菜单入口按有无动作显隐。 |

组名通过 `AutomationProperties.Name` 提供。应用显式提供的可访问名称优先，标签用于生成默认名称及纯图标提示。组级 `IsEnabled` 沿标准有效状态传播。应用需要禁用某个命令同时保留该项可聚焦时，使用 `IsActionEnabled` 表达该语义。

模板协作部件与主题伪类见 [实现原理](implementation.md#6-生命周期与模板接入)。公共样式入口包括组的 `item`、`menuTrigger` 和子项的 `content`、`icon`，完整定义见 [Semantic Part 契约](semantic-part.md)。

## 4. 行为与状态模型

每个操作段独立参与 Tab 顺序。横向方向键按视觉方向循环，纵向使用上下键。Home 与 End 到达首尾可聚焦项。Enter 和 Space 遵循按钮语义，链接通过 Enter 打开。菜单箭头可用 Enter、Space 或向下键打开，菜单关闭时按关闭原因恢复焦点或继续 Tab 导航。

高亮按有效悬停、触摸按压、打开的菜单触发器、键盘可见焦点依次选取目标。键盘导航取得高亮后，静止指针等待下一次移动再接管。鼠标点击获得焦点后，指针离开会退出悬停反馈。组级禁用清理按压和高亮并关闭菜单。

当前标签和图标即时反映业务绑定。预留过的文案原位换词，超出预留宽度的文本由内容槽做有限过渡。激活后一秒内的首次有效标签变化触发礼貌播报，复位时保持安静。减少动效时高亮直接定位，标签与菜单保留淡化。关闭动效时直接呈现终态。

## 5. 视觉与主题模型

父主题拥有外框、视口、分隔与高亮。子项主题拥有图标、标签槽、内容按压和焦点环。两者通过明确的属性和值协作，菜单内部沿用 `DropdownButton` 与 `MenuFlyout` 的契约。

桌面控件包导出类型键默认主题，Arc 桌面主题包提供取值。外框尺寸、段间分隔、高亮内缩和内容反馈按 Token 设计求值。Light／Dark 使用各自作用域的有效配色，显式 `Theme` 依 AtomUI 优先级生效。[Token 设计](token.md) · [AtomUI 6.3.2 注册契约](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/architecture/foundations/control-registration-contracts.md)

## 6. 控件家族或集成关系

操作段复用 AtomUI 公共按钮基类与 `ICommand`。更多操作的数据类型只依赖共用层，终端负责弹出方式、输入策略和尺寸。桌面接入以 AtomUI 6.3.2、Avalonia 12.2.0 和现有 `UseDesktopArcControls()`、`UseArc(language => language.AddDesktopControls())` 为基线。[依赖版本](../../../../../build/Version.props) · [Arc 控件接入](../../../../modules/arc-controls/design.md#应用接入)

Gallery 以文档操作、缩放、实色编辑操作展示公开用法。其余命令工具栏可继续通过 `ArcCommandGroup.Create` 消费既有组合入口。[Gallery 路由](../../../../../gallery/ThemeArcGallery/GalleryCatalog.cs) · [现有命令组](../../../../../src/AtomUI.Desktop.Controls.Themes.Arc/Buttons/ArcCommandGroup.cs)

## 7. 兼容性不变量

- 每个操作项拥有唯一可访问的焦点与激活目标。按压、折叠、临时换词和弹层开合沿用同一实例与命令绑定。
- 同一个按钮的可视区域、命中区域和焦点位置始终一致。内容缩放只改变反馈层，菜单箭头和相邻项的排列矩形保持稳定。
- 横向溢出时维持单行布局。组内滚动与外层竖向滚动各自按轴处理。
- 公开类型键、Semantic Part 名称、选择路由、Setter 目标类型及其数量约束共同构成换主题契约。

## 8. 专项模型

按钮组的布局模式由视口、展开自然宽度和折叠自然宽度决定。横向模式依次为展开、图标折叠和水平溢出。纵向按最宽项对齐。自定义内容和纯文字项保留其可读内容。

组的更多动作是单独集合，触发器位于视觉末尾。它与普通段共享按压、焦点和高亮的语义，展开会话由桌面弹层管理。测量、滚动和锚点算法集中在 [实现原理](implementation.md#8-内部算法与关键流程)。

## 9. 文档导航与验证策略

公共 API 用普通应用与 Gallery 的 AXAML 验证，状态转换用真实 Headless 指针和键盘验证。默认主题、Arc 取值、应用作用域与生成 Semantic Part Style 分别验证实际命中。依赖图、注册入口与模板接入的具体验收见 [实现原理](implementation.md#11-测试与验证)。[Semantic Part 契约](semantic-part.md) · [Token 设计](token.md) · [控件变更记录](changelog.md) · [分类入口](../overview.md)
