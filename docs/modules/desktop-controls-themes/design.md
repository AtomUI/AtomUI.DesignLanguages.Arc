# 桌面控件主题与语言模板

**工程**　[AtomUI.Desktop.Controls.Themes.Arc](../../../src/AtomUI.Desktop.Controls.Themes.Arc/AtomUI.Desktop.Controls.Themes.Arc.csproj)　·　[子模块索引](../overview.md)

本包引用桌面控件与共用 Arc 主题包，由 `AddDesktopControls()` 注册 112 个桌面及 2 个共用规则。每个控件族的 Token 规则、语言级 AXAML 及与该控件相关的动效适配放在该族目录。语言只改变取值时沿用默认 ControlTheme；需要改测量、遮挡或层叠关系时，由本包提供类型相同的语言主题。普通应用和 Gallery 消费同一份主题资产。[多设计语言控件契约](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/engineering/development/multi-language-control-contracts.md)

## 模板与资源

| StyleKey 或控件关系 | 当前资源入口 |
| --- | --- |
| Button、SubmitButton、ResetButton | 三种终端各有独立规则。Button 已导出 Arc 语言主题，SubmitButton 与 ResetButton 继续消费框架模板和生效取值。G02 核对实例显式 Theme 的优先级及双页交互。 |
| IconButton、WindowTitleBarButton | IconButton 有自己的默认主题和共享取值路径，WindowTitleBarButton 有独立 StyleKey／Own Token。ItemDeleteButton 等框架部件沿用 IconButton 视觉。 |
| AutoComplete、SearchEdit、LineEdit | 终端按各自 owner 求值，框架组合部件沿用 LineEdit／SearchEdit 的 StyleKey。 |
| ScrollBar、ScrollBarThumb、ProgressInfoPresenter | 默认资源来自控件包，滚动装饰从 ScrollViewer 宿主读取，进度内容呈现复用 ContentPresenter。 |

普通应用的实际启动与共享模板命中见 [K09](../../planning/arc-desktop/tasks.md#k09)。

## Button 资产与视觉树

建议用 `Buttons/Themes/ArcButtonResources.axaml` 声明 `AtomUI.Theme.Arc.AtomUI.Desktop.Controls.Button`，用相邻模板资源承载 Arc 视觉树。工程接入主题资产生成和包身份；装载时按当前作用域与 StyleKey 选择主题。参照 Shadcn 通过 `BasedOn` 复用 `AtomUI.Button.Appearance`。逐一核对引用的共享选择器、部件名和继承的加载透明度。表单 Submit／Reset 要共用时各自导出对应终端键，并使用该终端控件的有效资源。[Shadcn 主题](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/DesignLanguages/Shadcn/AtomUI.Desktop.Controls.Themes.Shadcn/Buttons/Themes/ShadcnButtonResources.axaml) · [共享外观](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Buttons/Themes/ButtonAppearanceResources.axaml)

| 模板目标 | 布局与语义 |
| --- | --- |
| 按钮根、背景与边框 | 根保留命令、焦点及可访问身份；背景绘制生效的变体和禁用态。按压变换遵循当前用途。 |
| 活动标签、图标 | 遵循 `Content`、`ContentTemplate`、`IconPlacement`、对齐和用户尺寸。保留共享样式依赖的部件类型及名称。公开 content 对应单个 ContentPresenter；icon 可同时命中用户图标和加载图标部位。 |
| 加载层 | spinner 居中叠放。隐藏标签的绘制，保留其测量与按钮名称；确认基础样式的 `:loading` 处理不会把根误作禁用态。 |
| 退出层 | 仅在可安全重现的文字或图标替换时暂存旧呈现。排除输入、自动化朗读和有效 content 语义；完成或被取代时清理。 |

按 `ButtonIconStyle`、`ButtonContentStyle` 验证公开语义部件仍命中。改变圆角、模板或图标内容后，以控件正常入口验证点击、焦点、颜色与组内连接。忙碌时视觉表现和“只执行一次”分别验证。兼容性判断包括 `IsLoading` 与 `IsEnabled`、`Command.CanExecute` 各自的语义，失败或完成的文案由应用设置。[Button 部件契约](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/controls/desktop/general/button/semantic-part.md) · [动效状态与释放](../motion/design.md)

## Button group、SplitButton 与浮层

普通命令组以 `CompactSpace` 和独立按钮评估接合布局。共享高亮仅由显式作为命令组使用的容器负责，并读取实际排列后的活动项矩形。普通输入组合、持久选中的 `Segmented` 各自保留现有交互语义。SplitButton 的主操作区与菜单箭头分开处理；可定位浮层的箭头保留颜色反馈和稳定锚点。菜单的打开、关闭、Esc 和焦点返回仍由现有控件负责。[按钮组参考](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button-group/button-group.tsx) · [AtomUI SplitButton](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/SplitButton/SplitButton.cs)

Arc 的 SplitButton 模板保留 AtomUI 的主、次按钮部件及语义标记。主样式（中性实心）与默认描边次样式统一使用 12/14/16 DIP 分档控制圆角矩形；实心接缝以静止底色承托恒定不透明的 Oklab 18% 对比色细线（悬停/按下不发亮），细线两端按外框描边内收。按下主动作区时整枚 SplitButton 按总宽度整体缩放，接缝与上下边缘保持齐平；默认 AntDesign 下拉箭头随菜单状态旋转，按下次按钮仅呈现颜色反馈并保持弹层锚点稳定。下拉弹层统一使用 20 DIP 外圆角、1 DIP 单描边、5 DIP 内边距、192 DIP 最小宽与同心 14 DIP 菜单项圆角（`11 DIP` 左右内边距、`10 DIP` 图标间距）。

在截图对应的 Sizes 示例中，2× Headless／Skia 先记录到大号主区 50 DIP、次区 52 DIP。修复后次区使用同档图标留白与成比例的下拉箭头（Small/Middle `12 DIP`，Large `14 DIP`），主区与次区在各档尺寸下高度严格齐平（36/44/50 DIP）。实帧中接缝为 2 物理像素，底色与外框连续。

SplitButton Showcase 使用 GalleryBase 的 Examples 和 Semantic Parts 页签。示例卡片覆盖命令、四档尺寸、危险和禁用状态、内容及图标、三种触发方式、定位与弹层宿主、钉住、动效配置与恢复，以及实例级主题覆盖。语义页使用真实分组菜单和子菜单，预览隐式 `root` 与七个公开部件。示例源码可从各卡片打开，控件仍使用桌面包的公共入口。[Showcase 源码](../../../gallery/ThemeArcGallery/ShowCases/SplitButtons/SplitButtonShowcase.axaml)

ArcUI 对照用 AntDesign 的复制、勾选和下拉图标。连续点击主区与次区时，两个图标按同一个渲染时间采样，主区按内容自然宽度变化，次区保留位置与尺寸。1300 × 900 DIP 的 Headless／Skia 场景核对了图标交叠实帧、复制后展开菜单和语义页的两级弹层。脚本断言次区坐标在点击前、立即开菜单后及动画完成后完全相同，并验证 Esc 将焦点交回次区。原生 Popup 的窗口后端与原生帧时间保留为实机验收项。[ArcUI SplitButton 源码](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/split-button/split-button.tsx)

基础用法与 ArcUI 对照沿用 GalleryBase 的双列布局。1300 × 900 DIP、2× 渲染时，两张卡位于同一行，各宽 474 DIP。保留原布局仅切换 `CardShadow` 的对照中，圆角外采样由 `#F4F4F4` 恢复到页面的 `#FFFFFF`。示例区通过作用域 Token 关闭卡片阴影，圆角和描边继续读取主题值。

复用相同入口为后续 Switch、Dialog、Menu 挂载对应参数或模板。Switch 轨道、滑块是独立目标；Dialog 表面与遮罩也分开播放。首批验收边界及对照操作见[测试设计](../tests/design.md)。
