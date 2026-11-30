# AtomUI 终端 Token 归属清单

[总计划](plan.md) · [研发任务台账](tasks.md)

基线为 [AtomUI v6.3.1 控件包](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/AtomUI.slnx)。从四个控件包的源码读取非抽象 `[ControlDesignToken]` 绑定类型，再与该版本已知完整取值包的终端类型集合比对。两者在四包均逐名相同。共用 2、桌面 112、ColorPicker 4、DataGrid 1，共 **119 个终端**。抽象 Token 参与继承字段赋值，不作为额外终端计数。项目正式消费时还须用生成 schema 和实际 NuGet 宿主验证，不以源码清点代替运行结果。

每个终端只归一个 K 任务。该任务负责初始完整 Own 赋值和合法有效 Global 覆盖。后续 P／B 任务在这一基础上精修视觉与交互，交接后按控件族串行合入同一个规则或 AXAML。没有 Arc 同名项的终端采用书面标明的桌面语义映射，仍须验收，不能按不适用略去。单项证据 ID 为“工作包／Token 名”；目前均待实现。

| 汇总验收 | 输入与判据 |
| --- | --- |
| [K09](tasks.md#k09) | 启用共用＋桌面包，验证 2＋112 项，无重复、无缺失，代表状态实测模板命中。 |
| [K10](tasks.md#k10) | 汇入可选的 4＋1 项，验证 119 项生效、精确 schema 配对及独立启用组合。 |

<a id="k01"></a>

## K01 · 共用控件包 2 项终端规则（2 项）

[K01](tasks.md#k01) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| Avatar | [AvatarToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Controls/Avatar/AvatarToken.cs) | 头像在个人／多人集合、溢出与显式尺寸下保持正确底色和内容对比。 |
| Icon | [IconToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Controls/Icon/IconToken.cs) | 用户显式画刷、禁用色及回退图形在两种外观实际命中。 |

<a id="k02"></a>

## K02 · 桌面按钮、表单与紧凑布局基础取值（12 项）

[K02](tasks.md#k02) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| Buttons | [ButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Buttons/ButtonToken.cs)、[HyperLinkButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Buttons/HyperLinkButtonToken.cs) | 主、次、文字与超链接分别检查状态；固定宽按钮和自然宽按钮读到对应尺寸。 |
| ButtonSpinner | [ButtonSpinnerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ButtonSpinner/ButtonSpinnerToken.cs) | 按住增减、达到上下界、移出后停止；步进边框及禁用状态可辨。 |
| DropdownButton | [DropdownButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/DropdownButton/DropdownButtonToken.cs) | 按键展开并选择菜单项；箭头、内容、分隔与实际命中对应。 |
| FloatButton | [FloatButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/FloatButton/FloatButtonToken.cs) | 独立浮动动作及返回顶部在滚动容器内可点，焦点与阴影随状态改变。 |
| Form | [FormToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Form/FormToken.cs)、[ResetButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Form/ResetButtonToken.cs)、[SubmitButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Form/SubmitButtonToken.cs) | 字段校验失败时定位错误；修正后提交一次，再重置恢复初值；重置与提交模板 owner 分开。 |
| OptionButtonGroup | [OptionButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/OptionButtonGroup/OptionButtonToken.cs) | 改变选项与焦点；验证相邻项边界和当前项，不把瞬时命令高亮写成选择。 |
| Space | [CompactSpaceAddOnToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Space/CompactSpaceAddOnToken.cs)、[SpaceToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Space/SpaceToken.cs) | 紧凑组合首中末项圆角、边框和附加元素在布局方向改变后仍接合。 |
| SplitButton | [SplitButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/SplitButton/SplitButtonToken.cs) | 左右两区独立命中；菜单期间箭头边界和主动作计数稳定。 |

<a id="k03"></a>

## K03 · 桌面输入、选择与日期基础取值（29 项）

[K03](tasks.md#k03) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| AutoComplete | [AutoCompleteSearchEditToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/AutoComplete/AutoCompleteSearchEditToken.cs)、[AutoCompleteTextAreaToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/AutoComplete/AutoCompleteTextAreaToken.cs)、[AutoCompleteToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/AutoComplete/AutoCompleteToken.cs) | 搜索编辑、普通编辑、多行编辑分别在候选、空结果和关闭状态读取正确角色。 |
| Calendar | [CalendarToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Calendar/CalendarToken.cs)、[LunarCalendarToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Calendar/LunarCalendarToken.cs) | 公历月视图与农历视图换月、选日和禁选日期均有可辨状态。 |
| Cascader | [CascaderToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Cascader/CascaderToken.cs) | 逐级进入、折返并选择叶节点，列／路径高亮不残留旧值。 |
| CheckBox | [CheckBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/CheckBox/CheckBoxToken.cs) | 未选、已选与不确定状态可辨，Space 与禁用行为正确。 |
| ComboBox | [ComboBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ComboBox/ComboBoxToken.cs) | 编辑／只读选择下拉并回填，焦点回到正确输入。 |
| DatePicker | [DatePickerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/DatePicker/DatePickerToken.cs)、[RangeDatePickerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/DatePicker/RangeDatePickerToken.cs) | 单日及区间打开、确认或取消；第二端点和跨月高亮随实际值。 |
| DateViewer | [DateViewerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/DateViewer/DateViewerToken.cs)、[RangeDateViewerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/DateViewer/RangeDateViewerToken.cs) | 单值／范围视图变更月份或端点后展示状态同步。 |
| Input | [LineEditToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Input/LineEditToken.cs)、[SearchEditToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Input/SearchEditToken.cs)、[TextAreaToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Input/TextAreaToken.cs)、[TextBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Input/TextBoxToken.cs) | 分别给 LineEdit、TextBox、SearchEdit、TextArea 输入或清空文字；错误和禁用走真实模板。 |
| Mentions | [MentionsToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Mentions/MentionsToken.cs) | 键入提及符、过滤并选中建议，浮层和正文对齐光标。 |
| NumericUpDown | [NumericUpDownToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/NumericUpDown/NumericUpDownToken.cs) | 输入并步进至边界，值、步进器样式与禁用逻辑一致。 |
| OtpLineEdit | [OtpLineEditToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/OtpLineEdit/OtpLineEditToken.cs) | 键盘逐位、粘贴和退格，活动格与绑定值一致。 |
| RadioButton | [RadioButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/RadioButton/RadioButtonToken.cs) | 组内切换后只有有效值被标记，聚焦与选中可区分。 |
| Rate | [RateToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Rate/RateToken.cs) | 悬停预览和提交评分分开，失焦后显示真实选择。 |
| Segmented | [SegmentedToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Segmented/SegmentedToken.cs) | 切换有效项时滑块贴合目标矩形，调整布局后仍与项对齐。 |
| Select | [SelectToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Select/SelectToken.cs) | 空值、禁用选项、单选／多选及键盘关闭后读数正确。 |
| Slider | [SliderToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Slider/SliderToken.cs) | 改变数值、方向和有效范围后，手柄、轨道及焦点命中一致。 |
| Switch | [ToggleSwitchToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Switch/ToggleSwitchToken.cs) | 检查深色中性轨道和滑块反转，动作后业务值与静止位置一致。 |
| TimePicker | [RangeTimePickerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TimePicker/RangeTimePickerToken.cs)、[TimePickerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TimePicker/TimePickerToken.cs) | 编辑时分、打开面板后取消，再确认；两条路径值不同且正确。 |
| TreeSelect | [TreeSelectToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TreeSelect/TreeSelectToken.cs) | 展开分支再选择叶项，输入区与树内当前项同步。 |
| Upload | [UploadToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Upload/UploadToken.cs) | 接收／拒绝文件、重试与删除时检查列表、拖放和错误反馈。 |

<a id="k04"></a>

## K04 · 桌面结构、导航及列表基础取值（23 项）

[K04](tasks.md#k04) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| Breadcrumb | [BreadcrumbToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Breadcrumb/BreadcrumbToken.cs) | 回到祖先路径并调整窗口宽度，当前项可读且键盘可达。 |
| Collapse | [CollapseToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Collapse/CollapseToken.cs) | 收起一项并打开另一项，标题可操作、内容高度收束。 |
| Expander | [ExpanderToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Expander/ExpanderToken.cs) | 动画中反向切换，内容裁切、尺寸及焦点保持有效。 |
| GroupBox | [GroupBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/GroupBox/GroupBoxToken.cs) | 有／无标题及紧凑内容下边框间隙、标题基线正确。 |
| ListBox | [ListBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ListBox/ListBoxToken.cs) | 滚过已选项再回到其位置，选择与悬停区分且回收行不串色。 |
| ListView | [ListViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ListView/ListViewToken.cs) | 切换选中并滚动后行状态、分隔和子项内容仍与数据对应。 |
| NavMenu | [NavMenuToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/NavMenu/NavMenuToken.cs) | 打开子级、切换活动项、收起导航，层级高亮和键盘路径正确。 |
| Pagination | [PaginationToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Pagination/PaginationToken.cs)、[SimplePaginationToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Pagination/SimplePaginationToken.cs) | 完整／简洁分页走到末页再回退，当前页及不可用动作可辨。 |
| ScrollViewer | [ScrollViewerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewerToken.cs) | 保留高度、可见滚动条和内外滚动；边界处输入正确传递。 |
| Separator | [SeparatorToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Separator/SeparatorToken.cs) | 水平与垂直分隔线在浅深表面可见，尺寸不挤压邻项。 |
| Splitter | [SplitterToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Splitter/SplitterToken.cs) | 移动手柄至约束边缘；改变一侧尺寸后邻区与实际指针位置对应。 |
| SplitView | [SplitViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/SplitView/SplitViewToken.cs) | 展开收回侧栏，主区空间和遮罩按模式恢复。 |
| Steps | [StepsToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Steps/StepsToken.cs) | 切换当前步骤，已完成、活动与待处理的指示及文字可辨。 |
| TabControl | [CardTabControlToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TabControl/CardTabControlToken.cs)、[TabControlToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TabControl/TabControlToken.cs) | 普通／卡片页签切换后内容和选中页头属于同一项。 |
| TabControl/TabStrip | [CardTabStripToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TabControl/TabStrip/CardTabStripToken.cs)、[TabStripToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TabControl/TabStrip/TabStripToken.cs) | 普通／卡片条在滚动或窄宽下活动标记仍在可见项上。 |
| Transfer | [ListTransferToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Transfer/ListTransferToken.cs)、[TransferListViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Transfer/TransferListViewToken.cs)、[TransferTreeViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Transfer/TransferTreeViewToken.cs)、[TreeTransferToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Transfer/TreeTransferToken.cs) | 列表与树的双向转移、取消选择和过滤后回流，计数、可用按钮与选中值相符。 |
| TreeView | [TreeViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/TreeView/TreeViewToken.cs) | 展开、折叠及键盘导航；缩进、符号和瞬时悬停命中原节点。 |

<a id="k05"></a>

## K05 · 桌面窗口、菜单、浮层与宿主基础取值（21 项）

[K05](tasks.md#k05) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| AdornerLayer | [AdornerLayerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/AdornerLayer/AdornerLayerToken.cs) | 聚焦、关闭浮层及离页后，装饰层不拦截底层控件输入。 |
| Dialog | [DialogToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Dialog/DialogToken.cs) | 模态打开、取消、快速重开，遮罩、按钮区和焦点恢复正确。 |
| Drawer | [DrawerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Drawer/DrawerToken.cs) | 边缘打开和反向关闭，尺寸、边界及宿主清理可见。 |
| Flyouts | [FlyoutHostToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Flyouts/FlyoutHostToken.cs)、[MenuFlyoutPresenterToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Flyouts/MenuFlyoutPresenterToken.cs)、[TreeViewFlyoutPresenterToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Flyouts/TreeViewFlyoutPresenterToken.cs) | 普通宿主、菜单及树型呈现器分别打开并撤销；各自 owner 和焦点正确。 |
| Menu | [ContextMenuToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Menu/ContextMenuToken.cs)、[MenuItemGroupToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Menu/MenuItemGroupToken.cs)、[MenuToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Menu/MenuToken.cs) | 菜单、分组、上下文触发经过键盘选择与 Esc，分隔、禁用、活动项可区分。 |
| Message | [MessageCardToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Message/MessageCardToken.cs) | 短消息进入、停留、退出；离开后无遗留输入层。 |
| MessageBox | [MessageBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/MessageBox/MessageBoxToken.cs) | 用对话结果关闭，默认／取消按钮及前景对比可辨。 |
| Notifications | [NotificationCardToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Notifications/NotificationCardToken.cs) | 多条通知堆叠、逐条关闭，剩余项重新排列。 |
| Popup | [PopupToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Popup/PopupToken.cs) | 窗口边缘定位并关闭再开，实际位置和宿主数量正确。 |
| PopupConfirm | [PopupConfirmToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/PopupConfirm/PopupConfirmToken.cs) | 确认与取消分别返回一次，遮挡和锚点边界可核验。 |
| Primitives/ArrowDecoratedBox | [ArrowDecoratedBoxToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Primitives/ArrowDecoratedBox/ArrowDecoratedBoxToken.cs) | 改变弹出侧与圆角后箭头与表面连接，边缘不截断。 |
| Tooltip | [ToolTipToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Tooltip/ToolTipToken.cs) | 第一次进入、快速换目标和失焦退出；提示色对与锚点正确。 |
| Tour | [TourToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Tour/TourToken.cs) | 跨两个目标前进／后退，遮罩孔、说明、退出焦点对应当前步骤。 |
| Window | [WindowToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Window/WindowToken.cs) | 普通窗口调整大小、激活／失活，表面和标题边界统一。 |
| WindowTitleBar | [WindowTitleBarButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/WindowTitleBar/WindowTitleBarButtonToken.cs)、[WindowTitleBarToggleButtonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/WindowTitleBar/WindowTitleBarToggleButtonToken.cs)、[WindowTitleBarToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/WindowTitleBar/WindowTitleBarToken.cs) | 普通标题按钮、切换按钮和标题栏分别检查悬停、按压、禁用与命中区。 |

<a id="k06"></a>

## K06 · 桌面内容、进度与装饰基础取值（27 项）

[K06](tasks.md#k06) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| Alert | [AlertToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Alert/AlertToken.cs) | 成功／错误及可关闭状态；关闭后布局收束。 |
| Avatar | [AvatarGroupToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Avatar/AvatarGroupToken.cs) | 头像在个人／多人集合、溢出与显式尺寸下保持正确底色和内容对比。 |
| Badge | [CountBadgeToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Badge/CountBadgeToken.cs)、[DotBadgeToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Badge/DotBadgeToken.cs)、[RibbonBadgeToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Badge/RibbonBadgeToken.cs) | 点、数值、缎带徽标分别在相邻控件上核对位置、对比和更新。 |
| BorderBeam | [BorderBeamToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/BorderBeam/BorderBeamToken.cs) | 启用、关闭、离页时边框与持续光效正确收束，不截掉内容。 |
| Card | [CardToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Card/CardToken.cs) | 图文卡与不同操作区在选定主题下层次、内边距及分隔一致。 |
| Carousel | [CarouselToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Carousel/CarouselToken.cs) | 箭头与拖动换页后索引、焦点、当前指示一致。 |
| Descriptions | [DescriptionsToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Descriptions/DescriptionsToken.cs) | 短／长字段、标题与值对齐；窄窗口及多行内容可读。 |
| Empty | [EmptyToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Empty/EmptyToken.cs) | 空数据、显示恢复动作、恢复后内容正常接替。 |
| ImagePreviewer | [ImageGroupPreviewerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ImagePreviewer/ImageGroupPreviewerToken.cs)、[ImagePreviewerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ImagePreviewer/ImagePreviewerToken.cs) | 单图与组图切换、缩放并关闭，遮罩与焦点恢复正确。 |
| MarqueeLabel | [MarqueeLabelToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/MarqueeLabel/MarqueeLabelToken.cs) | 有溢出时滚动、能容下时静止，减少模式下文字仍可读。 |
| ProgressBar | [CircleProgressToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ProgressBar/CircleProgressToken.cs)、[DashboardProgressToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ProgressBar/DashboardProgressToken.cs)、[ProgressBarToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ProgressBar/ProgressBarToken.cs)、[StepsProgressBarToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/ProgressBar/StepsProgressBarToken.cs) | 条形、圆形、仪表盘及步进样式分别到达已知进度；数值与绘制一致。 |
| QRCode | [QRCodeToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/QRCode/QRCodeToken.cs) | 有效内容生成码，失效与重载状态前景对比可读，恢复后内容可用。 |
| Result | [ResultToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Result/ResultToken.cs) | 完成、错误、附加操作区域的图标、标题和按钮可访问。 |
| Skeleton | [SkeletonToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Skeleton/SkeletonToken.cs) | 从占位到实际内容，减少模式和离页后保持静态或结束帧工作。 |
| Spin | [SpinToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Spin/SpinToken.cs) | 忙碌开始、结束和卸载；遮罩及指示器能在正确范围释放。 |
| Statistic | [StatisticCountUpToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Statistic/StatisticCountUpToken.cs)、[StatisticToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Statistic/StatisticToken.cs)、[TimerStatisticToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Statistic/TimerStatisticToken.cs) | 数值、变化量、倒计时和归零终态按各自 Token 命中。 |
| Tag | [CheckableTagToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Tag/CheckableTagToken.cs)、[TagToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Tag/TagToken.cs) | 静态、可选择标签与禁用样式，选择与移除各走对应动作。 |
| Timeline | [TimelineToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Timeline/TimelineToken.cs) | 按时间分组显示、插入新项，时间点、连线与内容保持对齐。 |

<a id="k07"></a>

## K07 · 可选取色器包 4 项规则与注册（4 项）

[K07](tasks.md#k07) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| 根目录 | [ColorPickerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.ColorPicker/ColorPickerToken.cs)、[ColorPickerViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.ColorPicker/ColorPickerViewToken.cs)、[GradientColorPickerToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.ColorPicker/GradientColorPickerToken.cs)、[GradientColorPickerViewToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.ColorPicker/GradientColorPickerViewToken.cs) | 单色／渐变触发器和面板都要通过公开入口载入；核对即时、确认与取消模式。 |

<a id="k08"></a>

## K08 · 可选表格包 1 项完整规则与注册（1 项）

[K08](tasks.md#k08) 的关闭条件适用于以下全部终端。

| 上游控件族目录 | 终端类型与声明 | 正常控件的代表场景 |
| --- | --- | --- |
| 根目录 | [DataGridToken](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.DataGrid/DataGridToken.cs) | 排序、选择、横向滚动与回收行状态；检查固定列边缘与用户尺寸。 |
