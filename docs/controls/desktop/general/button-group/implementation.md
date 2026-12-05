# ButtonGroup 桌面版实现原理

PC 实现由共用控件、桌面终端及 Arc 桌面取值包组成。Gallery 通过相同的公开注册消费控件。

## 1. 实现定位

共用层拥有命令项、标签与折叠契约。桌面层拥有容器排列、输入、焦点、反馈和菜单会话。控件通过有效状态与模板协作，主题负责呈现。公共用法见 [架构设计](overview.md)。同组高亮以既有 `ArcButtonGroupHighlight` 的位置与速度接续为依据，菜单复用 AtomUI 6.3.2 的 `DropdownButton` 和 `MenuFlyout`。[现有高亮实现](../../../../../src/AtomUI.Desktop.Controls.Themes.Arc/Buttons/ArcButtonGroupHighlight.cs) · [AtomUI DropdownButton](https://github.com/AtomUI/AtomUI/blob/v6.3.2/src/AtomUI.Desktop.Controls/DropdownButton/DropdownButton.cs)

## 2. 源码文件结构

各工程的 ButtonGroup 专用源码位于 `ButtonGroup/`，共用呈现和取值入口见下表。主文件首先呈现公共注册字段、包装属性和事件，模板协作属性与运行时字段随后。需要 Avalonia 样式、绑定或覆盖的输入使用 `StyledProperty`，仅由所属控件持有的会话和播放状态使用私有字段。生成器规则与作用域登记沿用 [AtomUI 控件研发规范](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/engineering/development/control-development-guidelines.md)。

| 工程 | 文件 | 职责 |
| --- | --- | --- |
| `AtomUI.Controls.Arc` | `AbstractButtonGroup.cs`、`AbstractButtonGroupItem.cs` | 共享属性、容器契约及动作、链接的有效语义。 |
| `AtomUI.Controls.Arc` | `ButtonGroupAction.cs`、`AbstractButtonGroup.Layout.cs` | 更多操作数据与基于测量值的折叠判定。依赖方向为 Avalonia 与 AtomUI 共用控件层。 |
| `AtomUI.Desktop.Controls.Arc` | `ButtonGroup.cs`、`ButtonGroup.Layout.cs`、`ButtonGroup.Input.cs`、`ButtonGroup.Menu.cs` | 组控件、桌面容器管理、视口协作、输入反馈与弹层会话。 |
| `AtomUI.Desktop.Controls.Arc` | `ButtonGroupItem.cs`、`ButtonGroups/DesktopButtonGroupItem.cs`、`ButtonGroups/DesktopButtonGroupItem.Presentation.cs` | 桌面操作段、标签槽、焦点与按压呈现、可访问反馈。 |
| `AtomUI.Desktop.Controls.Arc` | `ButtonGroup.SemanticParts.cs`、`ButtonGroupItem.SemanticParts.cs` | 公开主题部件 descriptor。 |
| `AtomUI.Desktop.Controls.Arc` | `ButtonGroupToken.cs`、`Themes/ButtonGroupTheme.axaml`、`Themes/ButtonGroupItemTheme.axaml` | 终端 Own Token 和类型键默认模板。 |
| `AtomUI.Desktop.Controls.Themes.Arc` | `ArcButtonGroupTokenRule.cs`、`Buttons/ArcButtonMotionPreference.cs` | Arc 的桌面取值与作用域动效偏好投射。 |

## 3. 核心类职责

`AbstractButtonGroup` 继承 `ItemsControl`，承接直接子项与数据绑定。`AbstractButtonGroupItem` 复用共用 `AbstractButton` 的命令、内容与按钮激活契约，持有标签预留、有效链接与动作可用性。共用组的折叠判定以 DIP 数值为输入，容器引用、实际字体和视口由终端解释。

`ButtonGroup` 为数据项生成 `ButtonGroupItem`，直接声明的项使用原实例。一个容器对应一个实际操作段。组跟踪顺序、当前输入目标、呈现矩形及菜单会话。`ButtonGroupItem` 拥有内容和退出槽，只在视觉呈现层处理缩放和换词。更多动作有自己的触发器，`ButtonGroupAction` 绑定到有效 `MenuItem`，菜单项的导航、执行和关闭由 AtomUI 菜单会话承接。

## 4. 状态与数据流

```text
Items / ItemsSource -> ButtonGroupItem -> 实测展开宽度与紧凑宽度
有限视口宽度 + 实测宽度 -> 展开或折叠 -> 排列矩形与水平滚动范围
有效可用性 + 指针 / 焦点 / 弹层会话 -> 当前目标 -> 高亮矩形与分隔显隐
Click / Command / NavigateUri -> 业务状态 -> Label / Icon -> 内容槽和可访问名称
MoreActions -> 桌面菜单项 -> 菜单会话 -> 关闭原因与焦点归属
```

活动目标按容器及其当前数据身份追踪。项插入、换序和移除时先更新容器映射，再更新高亮目标。清空、禁用或失去会话时清理对应视觉状态。组级 `:vertical`、`:solid`、`:compact` 和 `:menu-open` 投射有效状态，`:highlight-visible` 驱动高亮透明度。子项的 `:icon-only` 和 `:action-disabled` 配合框架的 `:pressed`、`:disabled`、`:focus-visible`，由子主题决定可见反馈。伪类属于模板消费契约，当前项编号、Rect 和动画进度属于运行时状态。

## 5. 组合结构模型

下面的角色图定义两个目标 `ControlTemplate` 的组合关系。数据容器由 `ItemsPresenter` 背后的项布局承接。菜单呈现在 `DropdownButton` 管理的弹层根中，由触发器建立会话。

```text
ButtonGroupTheme → ButtonGroup
  Border（外框）
    ScrollViewer#PART_Viewport
      Panel（内容坐标系）
        Canvas#PART_Adornments（装饰层）
          Border#PART_Highlight
          分隔线节点
        Grid（操作与触发器布局）
          ItemsPresenter#PART_ItemsPresenter
            项布局面板
              ButtonGroupItem（每个已实现的操作项）
          DropdownButton#PART_MenuTrigger

ButtonGroupItemTheme → ButtonGroupItem
  Panel
    Panel#PART_LabelSlot
      StackPanel#PART_PressContent
        ContentPresenter#PART_Icon
        ContentPresenter#PART_Content
      Canvas
        ContentPresenter#PART_PreviousLabel
    焦点环
```

| 节点 | 来源与类型 | 生命周期 owner | 影响的 API | 稳定性与使用边界 |
| --- | --- | --- | --- | --- |
| 视口、项宿主 | `ButtonGroupTheme.axaml` 的 `ScrollViewer`、`ItemsPresenter` | `ButtonGroup` 模板 | `Orientation`、`ItemsSource`、`CollapseLabels` | `template-stable`，主题替换提供兼容节点。 |
| 高亮与分隔 | 组模板内的装饰层 | `ButtonGroup` 排列与播放会话 | 有效输入与动效 | `internal-observable`，外观通过 Token 和主题表达。 |
| 项容器 | `ItemsControl` 容器入口或直接声明的 `ButtonGroupItem` | 组内容器生命周期 | 项集合、命令 | `public`，组内定制走 `item`。 |
| 更多操作触发器 | 组模板内的 `DropdownButton` | 组模板及菜单会话 | `MoreActions`、`MoreActionsLabel` | `template-stable`，外部样式走 `menuTrigger`。 |
| 菜单呈现 | `DropdownButton` 建立的 `MenuFlyout` 会话 | 框架弹层宿主 | 动作集、命令与焦点 | `internal-observable`，组通过动作数据和开闭结果协作。 |
| 图标和内容 | 子项模板的 `ContentPresenter` | `ButtonGroupItem` 模板 | `Icon`、`Label`、`Content` | `template-stable`，分别承接 `icon` 和 `content`。 |
| 退出槽、焦点环 | 子项模板的反馈层 | `ButtonGroupItem` 播放与焦点 | 换词、可见焦点 | `internal-observable`，呈现层独立于命令和无障碍焦点。 |

`ButtonGroup` 在实际顶层容器准备时注入 `.semantic-item`，触发器模板声明 `.semantic-menu-trigger`。子项模板的图标和当前内容分别标记 `.semantic-icon` 和 `.semantic-content`。生成路由与 Setter 类型以 [Semantic Part 契约](semantic-part.md) 为准。

## 6. 生命周期与模板接入

| 分类 | Owner | Part 与公开类型 | 协作契约 |
| --- | --- | --- | --- |
| 必需 | `ButtonGroup` | `PART_Viewport` `ScrollViewer`、`PART_ItemsPresenter` `ItemsPresenter` | 视口提供实际滚动范围，宿主提供已实现的容器。 |
| 条件必需 | `ButtonGroup` | `PART_MenuTrigger` `DropdownButton` | 承载更多操作的模板提供该节点。默认模板保留节点并按动作集显隐。 |
| 可选 | `ButtonGroup` | `PART_Adornments` `Canvas`、`PART_Highlight` `Border` | 装饰层与操作段使用同一内容坐标系，高亮位于装饰层内。模板可仅呈现各段的焦点和命令。 |
| 必需 | `ButtonGroupItem` | `PART_LabelSlot` `Panel`、`PART_Content` `ContentPresenter` | 一个活动内容槽参与测量、排列和有效状态回放。 |
| 可选 | `ButtonGroupItem` | `PART_PressContent` `Control`、`PART_PreviousLabel` `ContentPresenter` | 模板可提供内容按压和旧标签淡出层，缺省时直接呈现静态终态。 |

初始化时继承框架的属性和命令规则。`OnApplyTemplate` 先回收旧 part 的会话、订阅、中继绑定和捕获，再按新 NameScope 接入。重新应用时从当前属性、容器身份及焦点回放呈现。已准备容器在离组或回收时清理组作用域 marker、输入订阅和旧关联。

Attach 时连接已实现的项、视口、当前范围 Token 与菜单事件。Detach、有效禁用、触发器被替换时收束旧播放，关闭并释放本 owner 的菜单会话。取消中的菜单打开和已经排队的回调以当前会话身份校验，旧会话的完成回调只能释放自身资源。

`ButtonGroupTheme.axaml` 和 `ButtonGroupItemTheme.axaml` 使用与各自 TargetType 一致的 `x:Type` 键，作为桌面控件包的默认主题资产由生成器发现。`UseDesktopArcControls()` 注册控件包，`UseArc(language => language.AddDesktopControls())` 登记 Arc 规则。默认 Theme Setter 提供有效视觉值，模板经 `TemplateBinding` 消费。父主题在本层选择器内设置子控件输入，子主题处理自身模板。[桌面注册入口](../../../../../src/AtomUI.Desktop.Controls.Arc/DesktopArcControlsBuilderExtensions.cs) · [Arc 取值入口](../../../../../src/AtomUI.Desktop.Controls.Themes.Arc/ArcDesktopControlsExtensions.cs)

## 7. 交互与事件处理

路由器以实际命中的操作段为反馈目标。鼠标与笔移动更新悬停，触摸只在有效按压期间参与高亮。键盘方向导航暂时释放指针目标，等待真实移动重新选中。焦点只由操作控件取得。整组禁用、指针取消、捕获丢失和项移除都结束按压。横向拖动交由视口消费，发生滚动手势时取消尚未提交的点击。

Tab 沿控件树正常遍历。横向箭头按实际视觉方向移动，纵向使用上下键。Home 与 End 选首尾可聚焦项。当操作段自身持有焦点时，组在隧道路由中优先处理这些导航键，使内外滚动容器保留各自轴向职责。模板内获得焦点的子控件仍按框架处理自身输入。项的点击、键盘和自动化激活进入同一可用性检查，保持正常的 Button 命令时序。

更多操作触发器通过框架 Click 入口打开菜单，方向键打开路径先交给该触发器。打开时以当前会话和实际锚点确定放置，横向使用视觉末端对齐，纵向使用起始端对齐。RTL 下由有效 `FlowDirection` 解析物理边，屏幕边沿的碰撞和翻转交给弹层宿主。Esc 或键盘打开的选择结束可返回触发器，Tab 关闭后按正常顺序前进或后退，外部点击交给实际命中的目标。动作集置空、owner 离树或禁用时清理弹层和临时焦点状态。

## 8. 内部算法与关键流程

### 测量、折叠与滚动

父控件取进入 `ScrollViewer` 前的有效宽度约束，扣除外框与内边距，得到内容视口宽度 `V`。根据实际模板、字号、图标、预留标签和尺寸档，无状态地计算每项展开宽度 `Wᵢ` 与可采用的折叠宽度 `Cᵢ`。纯文字项、自定义内容和已经纯图标的项使用其本身宽度。更多操作触发器在有动作时贡献宽度 `M`，相邻分隔绘制在接缝处。

- 横向展开需求为 `Σ Wᵢ + M`。需求超出有限 `V` 且折叠开启时，采用 `Σ Cᵢ + M`。再次放宽时始终按展开需求判断恢复条件。
- 采用的宽度超出 `V` 时，固定外框视口并保留内容 extent。隐藏横向滚动条，支持横向输入和键盘焦点滚入。纯竖向输入沿外层滚动链处理。
- 纵向以最宽段为宽度，沿主轴顺排，保持各项等宽。无有限宽度约束时按自然宽度展开，空集合只呈现实际可用的更多入口。

展开测量独立于当前显示模式，避免折叠后因测得更窄而反复切换。字体、预留文案、内容、方向、动作集合及范围 Token 变化使相关测量失效。预留槽按最宽标签和图标占位确定段宽，当前图标与文字组合在槽内居中，图标与文字保持固定间距。未预留文案以当前呈现宽度为起点，完成后回到自然测量。实际视口因尺寸与滚动范围变化时重新核对焦点可见性。

### 高亮、分隔与内容动效

高亮与操作段使用同一内容坐标系。矩形从操作段的实际排列边界转换到装饰层，随共同内容滚动。两者之间已经包含在视觉变换中的偏移只应用一次。高亮首次出现时先定位再淡入，键盘换项直接定位，指针在段间移动时播放 Rect 动效。连续换向从当前呈现矩形与相邻帧速度接管。动画中段宽变化时重取实际矩形，终态与当前项对齐。零尺寸、失效目标或离组进入隐藏终态。

分隔线属于组内接缝，目标段左右或上下的两条线随有效高亮淡出。按压只缩放子项内容层，触发器保持独立的按压填充和角度反馈。短暂换词使用当前与退出槽交叉淡化。上一标签的呈现层标记 `AccessibilityView.Raw`，可访问焦点始终属于当前操作项。项保存最近一次成功激活的时间，激活后一秒内的首次有效标签变化触发礼貌播报并消费该记录。减少动效跳过空间变化，关闭动效同步提交终态。曲线与尺寸通过 [Token 设计](token.md) 取值。

## 9. 资源、性能与 AOT 边界

每组使用一个高亮与一个活动菜单会话。指针移动只更新目标和呈现状态，重复命中同一项直接复用已有目标。布局变化才重取几何，只有超出预留的标签宽度需要布局动效。有限动画使用 AtomUI 既有类型化属性通道、呈现采样和取消机制。触发器和图标复用现有控件及图标资产。

控制注册、默认类型键、Own Token 和 Semantic Part 走生成的静态入口。应用的公开 AXAML 使用精确控件类型与编译绑定，控件包消费关系沿现有 6.3.2 v5 启动清单。真实应用或打包消费检查以现有发布目标配置为准。[控件资产与清单契约](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/architecture/foundations/control-registration-contracts.md#35-清单版本与主题包迁移)

## 10. 维护不变量

- 组级可用性约束每个操作和更多菜单的激活。单次已接受的输入最多执行一次业务命令。
- 布局折叠依据展开目标宽度。收起、恢复和内容换词沿用操作段的稳定身份。
- 高亮、焦点、命中和菜单锚点以实际排列为依据。装饰层在透明、离场和播放期间均保持不可命中。
- 旧模板及菜单会话的释放早于新会话接管。容器清理与准备对称，旧数据的事件无法覆盖新项的状态。
- 共用层以命令数据和度量作为输入，桌面层拥有框架弹层、输入路由和实际模板。类型键、Token owner 和公开部件以有效模板组合作为验证单位。

## 11. 测试与验证

| 层 | 验收场景与判据 |
| --- | --- |
| 布局判定 | 覆盖有限／无限宽度、临界值、空项、仅纯文字及部分可折叠项。窄→宽往返收敛，预留文案变更时相邻项坐标一致。 |
| 行为与生命周期 | 用真实 Headless 指针和键盘重放 A→B→C→B、Tab、方向键、Home／End、RTL、禁用及 Escape。验证焦点滚入、内外滚动轴、按压取消、仅执行一次、关闭后的焦点和回收后的处理器数量。 |
| 主题与可访问性 | 验证默认主题、Arc Light／Dark、标准／减少／关闭动效、生成 Style 的实例范围和实际 Setter 取值。核对图标折叠后的名称、按钮和链接角色、禁用与展开状态、一次确认播报。 |
| 实际消费与 Gallery | 用普通 AXAML 应用启动，验证控件与 Token 的生成登记。Gallery 文档操作、缩放、实色编辑使用同一入口。检查狭窄视口中的左右段命中、横向 overflow 和外层竖向滚动，截取标准及紧凑终态对照。 |
| PC 宿主与包 | 在本次桌面宿主验证边沿翻转、焦点环与菜单关闭。用 Release 构建及包消费确认目标框架资产、依赖与启动登记。 |

复用现有的三段 80 DIP 指针换向轨迹，以及 Gallery 原有 550 DIP 窗口中的菜单、外层竖向滚动和 Enter 缩放场景。正式控件通过自身公开入口重放，以独立的菜单箭头接续原锚点与焦点断言。[共享高亮回归](../../../../../tests/ThemeArcGallery.Tests/ArcButtonGroupHighlightTests.cs) · [Gallery 命令组场景](../../../../../tests/ThemeArcGallery.Tests/ArcCommandGroupTests.cs)

[架构设计](overview.md) · [Semantic Part 契约](semantic-part.md) · [Token 设计](token.md) · [控件变更记录](changelog.md)
