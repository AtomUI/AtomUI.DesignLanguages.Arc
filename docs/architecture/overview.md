# AtomUI Arc 桌面设计语言架构

**设计稿 · 待评审 · 2026-11-30**

Arc 将 arc-library 的视觉与交互带入 AtomUI 桌面控件。应用通过标准 AtomUI 控件和命令使用 Arc；语言包提供设计值与动效，控件主题包可以改变控件的视觉树。Gallery 是这些公开能力的一个消费者，也是对照 Arc 原始例子的入口。

当前仓库有七个可打包的库工程、两个 Gallery 工程和一个测试工程。下文给出拟实现的 Arc 类型、注册入口、主题资产和验收条件。首批对照页为 Button 与 Button group。其余页面的顺序、系统级减少动效偏好的接入，以及框架扩展的发布各自另行确定。[解决方案](../../AtomUI.DesignLanguages.Arc.slnx) · [版本基线](../../build/Version.props)

工程与专题的实现边界见[子模块设计索引](../modules/overview.md)。动效的参数、状态机和扩展判据集中在[动效实现设计](../modules/motion/design.md)，资源选型见[字体与排版](../modules/fonts/design.md)和[图标资产](../modules/icons/design.md)。

## 1. 设计依据与对应关系

| 依据 | 本设计使用的内容 |
| --- | --- |
| AtomUI.DesignLanguages.Int，`e98a7d0` | 语言包与四个主题包的依赖方向、公开注册入口、Gallery 共用工程与桌面宿主的分工。[Int 架构] · [Int Gallery] |
| AtomUI 6.3.1，Avalonia 12.2.0 | 语言与 Token 求值、作用域主题解析、控件主题资产和统一动效播放。语言级模板以 Shadcn 的实际 Button 实现为接入先例。[语言编写指南] · [Shadcn Button 主题] |
| arc-library，`8302b52` | 固定参考实现。注册表有 121 个 UI 项、22 个 Block、2 个基础项。这些是参考项的数量，一个参考项可以组合多个 AtomUI 控件。[Arc 注册表] |
| Arc 官网组件页 | 提供示例名称、操作意图与导航关系。Gallery 保留可追溯的原页入口，并将数据、窗口、焦点、剪贴板和文件选择换成桌面用法。[Arc Button 页] · [Arc Button group 页] |

视觉基线取自固定版本的 Foundation 与组件 CSS；状态触发、时序及中断行为取自同版本组件源码。原页说明和源码有差异时，记录具体差异与采用值。例如 Button 页提到标签切换带轻微模糊，固定源码用透明度和 2 DIP 的上移完成入场。本设计以源码轨迹验收。[Foundation] · [Button 源码] · [Arc Button 页]

## 2. 工程边界与公开入口

| 工程 | 职责与依赖 |
| --- | --- |
| `AtomUI.DesignLanguages.Arc` | 引用 `AtomUI.Core`。定义 `ArcLanguage`、`ArcToken`、全局求值、共享时序、语言默认动效及拟定入口 `UseArc()`。 |
| `AtomUI.Controls.Arc` | 对齐 `AtomUI.Controls` 的跨平台定位，引用该框架包，承载 Arc 专有的共用控件、控件基类和交互行为。 |
| `AtomUI.Desktop.Controls.Arc` | 对齐 `AtomUI.Desktop.Controls` 的桌面定位，引用该框架包和 `AtomUI.Controls.Arc`，承载 Arc 专有的桌面控件。 |
| `AtomUI.Controls.Themes.Arc` | 引用共用控件包和 Arc 语言包。提供共用控件的取值规则及按需替换的 ControlTheme。 |
| `AtomUI.Desktop.Controls.Themes.Arc` | 引用桌面控件包和共用 Arc 主题包。拥有 Button 等桌面控件的 Arc 取值、语言主题及模板资产。 |
| `AtomUI.Desktop.Controls.ColorPicker.Themes.Arc`、`AtomUI.Desktop.Controls.DataGrid.Themes.Arc` | 各自引用对应控件包和桌面 Arc 主题包，分别提供取色器、表格取值与专用资产。应用可以按需启用。 |
| `ThemeArcGallery`、`ThemeArcGallery.Desktop` | 前者拥有页面、示例数据、命令与公开用法，后者配置平台、注册产品包并创建窗口。Gallery 已引用 Inter 字体包。 |
| `ThemeArcGallery.Tests` | 使用与应用一致的主题注册路径，验证作用域、模板、输入和动效。渲染测试与桌面原生交互的结果分别记录。 |

跨平台的 Arc 专有控件在共用控件工程定义抽象控件、共同状态和抽象 Token。终端控件工程拥有具体类型、终端 Token 和默认 ControlTheme。设计语言核心提供跨端通用的 Arc 动效参数，`.Themes.Arc` 工程为对应控件应用 Arc 取值。首个控件由 `UseDesktopArcControls()` 注册。[ActionButton 分层](../modules/arc-controls/design.md)

**注册。** 应用先启用所需 AtomUI 控件包，再通过 `UseArc` 和相应的 `AddDesktopControls`、`AddDesktopColorPicker`、`AddDesktopDataGrid` 登记 Arc 取值。Arc 的身份为 `Arc`，语言 Token 直接派生自 `LanguageDesignToken`。静态注册、类型化规则与 Token Schema 校验沿用 AtomUI；其他设计语言的具体取值包不作为 Arc 的运行依赖。[语言编写指南] · [项目依赖版本](../../Directory.Packages.props)

**包覆盖和视觉覆盖分别记录。** 启用某控件包时，其 Token 规则须通过该版本生成器与启动期的完整性检查。已有通用规则按框架契约解析，Arc 自有规则读取生效的 Global／Language Token，写全目标 Own Token。对于 Arc 源码里没有直接参照的 AtomUI 控件，规则可按相近的表面、层级与交互角色取值，并注明“桌面扩展”。两个 Showcase 的首批范围限定视觉验收，包注册仍需满足实际启用的控件契约。[语言编写指南]

## 3. Foundation 与 Token 求值

首版设计轴为 Default 风格、Desktop 形态、Default 密度和 Light／Dark 外观。小、中、大是控件尺寸档。默认强调色为 Neutral，另有 Violet、Blue、Green、Amber、Orange、Coral、Rose。默认换算采用根字号 16 时的 CSS 尺寸，1 CSS px 对应 1 Avalonia DIP，由渲染后端处理显示缩放。[Foundation]

| 角色 | 映射决策 |
| --- | --- |
| 表面、文字、边框 | 将 OKLCH 角色转换为 sRGB 颜色，保留透明度。背景、容器、浮层、弱化表面分别映射。深色外观使用上游独立色值。 |
| 主动作与强调色 | Arc 主按钮使用当前前景色作实底、背景色作标签色；链接与选择控件读取强调角色。按钮示例用 AtomUI 的 `Color=Default`、`Variant=Solid` 取得中性实底。选择轨道、字形与滑块可分别取值，例如深色 Neutral 使用浅色选中轨道和深色滑块。[Button 样式] · [Button 变体取值] |
| 几何与排版 | 控件、面板、大表面圆角分别为 18、26、34 DIP；按钮三档最小高度为 36、44、50 DIP，标签均为 14 DIP。正文采用 Inter；展示字体目标为 Geist，字体来源与分发确定前由 Gallery 提供字体回退。 |
| 品牌与层级 | 品牌渐变的起止色、渐变上的前景色进入语言角色。静止、抬升、浮动阴影按外观取值；组件读取与自身层级相应的角色。 |

求值顺序为种子、Arc 语言角色、共享 Global Token、各控件的有效 Global／Own Token。颜色和几何只在一处派生；AXAML 从当前 owner 的有效资源读取。需要控件消费的语言专有值先通过取值规则映射到该控件可读的资源。主题与内层作用域显式配置的槽位按 AtomUI 的冻结语义生效。一个页面内并列的浅色和深色预览由各自的 `ThemeConfigProvider` 提供资源。[语言编写指南] · [Foundation]

## 4. 语言级 ControlTheme

颜色、尺寸或过渡参数有差异时，沿用控件默认视觉树并提供 Arc 取值。节点位置、测量方式或叠放关系有差异时，在对应的 `.Themes.Arc` 工程提供编译的语言级 `ControlTheme`。控件类型、输入事件、命令和自动化语义归控件包；Arc 模板拥有绘制层、裁切边界、内容布局与动效目标。主题包中新增的 AXAML 以已有控件为目标，新增公开控件或新的控件 Token 属于控件包设计。[多设计语言控件契约]

### Button 主题的发现与选择

1. 桌面 Arc 主题包参照 Shadcn，在引入语言 AXAML 时启用 `AtomUIGenerateControlThemeAssetResources`，以程序集名设置 `AtomUIRegistrationPackageId`。生成器登记资产，预览和普通应用均从包的公开入口装载。[主题包工程]
2. Button 的导出键为 `AtomUI.Theme.Arc.AtomUI.Desktop.Controls.Button`，目标类型为 `AtomUI.Desktop.Controls.Button`。运行时使用当前作用域的语言 ID 与控件 `StyleKey` 的完整类型名查找语言主题；沿用公共模板的控件继续使用框架的默认主题路径。应用显式设置的 Theme 按原有优先级生效。[主题解析]
3. Arc Button 主题引用 `AtomUI.Button.Appearance` 复用尺寸、状态属性与公共外观，再将 `Template` 指向 Arc 的视觉树。逐项核对从基础样式继承的选择器，尤其是 `:loading` 对图标可见性、整颗按钮透明度的设置。SubmitButton、ResetButton 若复用相同视觉树，应各自消费本类型的有效 Token，并按各自的主题键接入。[Shadcn Button 主题] · [Button 公共外观]

### 模板部件与行为边界

Button 自身持有命令、键盘焦点和唯一的可访问动作。Arc 模板保留公共样式依赖的部件以及 root、icon、content 的语义类型与数量。加载时内容保留布局空间，指示器在按钮中央叠放；成功换词时只对自然宽度改变布局占位。实例显式尺寸和自定义内容继续生效。加载期间的命令抑制由控件行为验证。模板选择、部件、装载与重套模板的实现约束见[桌面控件主题](../modules/desktop-controls-themes/design.md)。[Button 部件契约]

## 5. 动效执行与扩展边界

Arc 的颜色与几何时序由语言核心给出，模板提供真实目标和布局约束。状态属性过渡使用 TokenTransitions，一次手势反馈使用 InteractionEffect，弹层开合通过 MotionScheme 与已有槽位解析。自然尺寸变化由内容呈现部件拥有；持续忙碌由指示器按状态和可见性管理。业务动作与视觉播放分别提交。标准、减少、关闭三种模式都要能呈现有效终态。[按压反馈协议] · [组件动效槽位]

首先通过现有机制实现按压、标签交叉淡化和组高亮。保存案例验证呈现部件能否测量新内容并安全移除旧内容；按钮组连续反向验证位置与速度接续。只有排除模板测量、作用域配置和重复写入后，才以可复测差距提出通用控件或 Core 扩展。完整时间表、目标、重入与释放策略，以及采样判据由[动效实现设计](../modules/motion/design.md)维护。[MotionPlayback]

## 6. Gallery 的页面与桌面场景

导航和搜索保留 Arc 原页的身份。一个页面可组合多个 AtomUI 控件，同一控件也可被多个页面引用。每页提供原页链接、桌面预览及能在普通 Arc 应用中使用的 AXAML／C# 示例。静态状态可并排展示 Light／Dark；涉及焦点、剪贴板、文件选择或异步操作时使用单个活动实例。工程上的组合复用不改变用户能找到的页面。[Int Gallery]

### 首批两页

| 页面与 Arc 原例 | 桌面呈现 | 对照重点 |
| --- | --- | --- |
| Button · 样式 | 在文档属性中放置主操作、次操作、轻量操作和删除示例草稿。示例映射依次为 Default/Solid、Default/Outlined、Default/Text、Danger/Outlined。 | 主按钮使用中性前景作实底；Danger 静止为普通边框，悬停时强调危险边框。禁用态分别保留各自层级。 |
| Button · 图标与尺寸 | 附件工具栏使用前置加号、后置箭头和纯图标按钮；用相同文案对照三档尺寸。 | 保留图标间距和可访问名称。窗口变窄时容器换行或收起标签，保留所选按钮尺寸。 |
| Button · 反馈与状态 | 复制文档链接走桌面剪贴板；上传示例选择本地文件后模拟任务。无选中附件时禁用移除。 | 呈现真实复制结果；取消文件选择保持原状态；本地模拟任务具备可重放的加载、完成和失败状态。 |
| Button · 保存后的标签 | 编辑标题后保存草稿，旁边保留取消按钮。成功后再次编辑可重放。 | 加载保宽、标签变化才调整自然宽度；键盘重复激活的命令次数可观测。 |
| Button group · 文档操作与缩放 | 文档工具栏对当前对象执行操作，末端箭头打开更多命令；画布工具栏显示可变化的缩放值。候选载体为 `CompactSpace`、普通按钮及菜单，完整分裂命令另用 `SplitButton`。 | 区分共享高亮与持续选中。鼠标、方向键和 Tab 经过同一组真实按钮。已预留的确认文字在原位切换；窄窗口收为图标时保留提示与名称。 |

官网同时有动作组和持续选择组。前者按下一项立即执行命令，后者改变所选值；只有后者适合直接映射到 `Segmented` 一类选择控件。桌面操作组的接合布局可以先复用 `CompactSpace`，共享高亮、方向键导航与标签收缩需要分别验收。达到普通应用可消费的组合之前，Gallery 标注其实际使用的组合与尚未覆盖的能力。[Arc Button 页] · [Arc Button group 页] · [Button group 源码]

### 后续页面的归属

| Arc 页面 | AtomUI 可复用对象 | 需要单独对照的行为 |
| --- | --- | --- |
| Action button | `AtomUI.Desktop.Controls.Arc.ActionButton` | 按钮内呈现等待和成功，异常回到起始标签并允许重试。[ActionButton 设计](../modules/arc-controls/design.md) |
| Copy button、Action swap | `Button`、图标与命令状态 | 分别观察剪贴板反馈和同一位置的动作切换。 |
| Split button、Floating button group、Expanding button group | `SplitButton`、命令按钮和组容器 | 双入口、跨项高亮、焦点触发的标签展开与邻项让位。 |
| Icon morph、Theme switcher、Confirm morph | 图标按钮、外观设置、内联确认组合 | 图标形变轨迹、外观提交与装饰动画的生命周期、确认和撤销后的焦点。 |
| Search field、Command palette | `SearchEdit`、分组结果列表与弹层 | 过滤、活动项与焦点联动。一个 Arc 命令面板案例可以由多个 AtomUI 控件完成。 |

## 7. 验收与交付边界

以下是首批设计验收条件，实施后填写实际结果。参数对照使用上文固定源码；静态检查可确认资源声明，视觉与交互结论以实际主题装载和真实输入为准。

| 验收项 | 复现场景 | 通过条件 |
| --- | --- | --- |
| 主题选择与隔离 | 普通应用入口启用 Arc 并显示标准 Button；同窗创建独立作用域，再设置并清除应用级显式 Theme。 | 选中 Arc 语言模板；明暗作用域独立，显式主题优先，清除后重新解析。通过生成的 Semantic Style 命中当前内容与图标。 |
| Button 样式与几何 | 浅色、深色各查看四种角色；切换一种非 Neutral 强调色；测量三档同文案按钮。 | 主按钮和选择强调色保持各自语义；最小高度为 36／44／50 DIP，圆角 18 DIP；禁用、悬停与键盘焦点可分辨。 |
| 按压与锚点 | 以指针按住图标、普通、宽按钮并释放，再打开工具栏末端菜单。 | 三档缩放按实际宽度生效且回到 1；菜单触发器的布局边界和锚点保持稳定。 |
| 保存生命周期 | 用键盘保存，忙碌时再次按 Enter，成功后立即编辑；分别观察自然宽度与固定宽度的按钮。 | 每次有效保存只提交一次；焦点保留，加载保宽；成功文字与邻项符合宽度契约，快速更新后只呈现最新状态。 |
| 组内导航与重入 | 先用方向键，再沿 A→B→C→B 移动指针；从箭头开菜单并按 Escape。 | 高亮与实际目标一致，可解释中途换向轨迹；关闭菜单后焦点回到触发器；装饰层不拦截命中。 |
| 减少、关闭与释放 | 两页分别重放减少与关闭模式，在换词或加载中离开页面。 | 状态信息和命令结果保持可读；减少模式省略空间运动，关闭模式即时到终态；脱离后旧会话、回调和指示器停止。 |

先验证语言注册、Token 与主题导出，再在同一桌面案例上记录模板命中、几何、输入和动效采样。Headless／Skia 用于可重复的布局与状态检查；系统文件选择、原生弹窗定位和桌面焦点返回另记实际后端。验收数据集中保留一份记录，页面仅链接至对应结论。首次显示、连续重入和退出各有明确终态后，才能据此决定是否扩展控件包或动效库。

[Int 架构]: https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/docs/architecture/overview.md
[Int Gallery]: https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/docs/modules/gallery-and-tests/design.md
[Arc 注册表]: https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry.json
[Foundation]: https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/foundation.css
[Button 源码]: https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.tsx
[Button 样式]: https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.module.css
[Button group 源码]: https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button-group/button-group.tsx
[Arc Button 页]: https://uiarc.dev/components/button
[Arc Button group 页]: https://uiarc.dev/components/button-group
[语言编写指南]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/guides/theming/writing-design-languages.md
[多设计语言控件契约]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/engineering/development/multi-language-control-contracts.md
[主题包工程]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn.csproj
[Shadcn Button 主题]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Buttons/Themes/ShadcnButtonResources.axaml
[主题解析]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Theme/ThemeManager.ScopedControlTheme.cs
[Button 部件契约]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/controls/desktop/general/button/semantic-part.md
[Button 公共外观]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Buttons/Themes/ButtonAppearanceResources.axaml
[Button 变体取值]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Buttons/Button.Variants.cs
[按压反馈协议]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/InteractionEffects/InteractionEffect.cs
[组件动效槽位]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/MotionScheme.cs
[MotionPlayback]: https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/Playback/MotionPlayback.cs
