# 桌面控件主题与语言模板

**工程**　[AtomUI.Desktop.Controls.Themes.Arc](../../../src/AtomUI.Desktop.Controls.Themes.Arc/AtomUI.Desktop.Controls.Themes.Arc.csproj)　·　[子模块索引](../overview.md)

本包引用桌面控件与共用 Arc 主题包，拟由 `AddDesktopControls()` 注册。每个控件族的 Token 规则、语言级 AXAML 及与该控件相关的动效适配放在该族目录。语言只改变取值时沿用默认 ControlTheme；需要改测量、遮挡或层叠关系时，由本包提供类型相同的语言主题。普通应用和 Gallery 消费同一份主题资产。[多设计语言控件契约](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/engineering/development/multi-language-control-contracts.md)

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

复用相同入口为后续 Switch、Dialog、Menu 挂载对应参数或模板。Switch 轨道、滑块是独立目标；Dialog 表面与遮罩也分开播放。首批验收边界及对照操作见[测试设计](../tests/design.md)。
