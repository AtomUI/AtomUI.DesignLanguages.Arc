# Arc 参考项与桌面验收清单

[总计划](plan.md) · [研发任务台账](tasks.md)

来源为固定提交 `8302b52` 的 [registry.json](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry.json)。以下 **145 个注册身份**逐项映射到工作包。分类按注册表的 item、ui、block，条目名链接到该项入口源文件。文件路径与网站分组可能不同，例如 OTP、命令面板、文件上传和通知中心在此版本注册为 Block。主题切换三个具名变体与默认项共用源码，各自保留场景身份。一个注册项可对应同一页面的可直达变体。

“承载”是待实现或待可行性验证的技术落点。现有控件可直接使用时提供 Arc 取值或模板；复合项交付公开可消费的组合或可移植示例；需要新绘制、编辑模型、手势或外部资源的条目由 F05 确定依赖。每行给一个**区分该条目的代表性验收**，完整属性、变体、关键输入和动效仍以该版本入口及同目录样式为准。实现前从原页选择并记录对应例子。验收身份为所属任务 ID 加条目名，详细结果写入台账。

内部引用指上游声明的其他注册项。为便于阅读，通用的 `arc-motion-tokens` 依赖统一记在 M01；其余引用逐行列出。若上游列表还附带 CSS、工具函数、组件资产或本地化，按该项完整 files 和源码实际用途处理。

<a id="f02"></a>

## F02 · ArcLanguage、种子与全局推导

验收负责人见[F02](tasks.md#f02)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [arc-foundation](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/foundation.css) | item | 语言核心与有效 Token | 同窗 Light、Dark 切换 Neutral 与 Violet；按钮保持中性实底，轨道、字形、文字和焦点各自取值。 | — |

<a id="m01"></a>

## M01 · 动效词汇、曲线与偏好

验收负责人见[M01](tasks.md#m01)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [arc-motion-tokens](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/motion-tokens.ts) | item | 语言级时序、曲线和作用域配置 | 逐值对照共享预设及 CSS 采样，标准／减少／关闭可独立重放。 | — |

<a id="p01"></a>

## P01 · 样板页一 · 基础 Button

验收负责人见[P01](tasks.md#p01)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [button](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.tsx) | ui | Button 的 Arc ControlTheme | 同文案三档高度；保存时保宽、spinner 居中；换词才推动相邻按钮，键盘重复激活只提交一次。 | — |

<a id="p02"></a>

## P02 · 样板页二 · 命令按钮组

验收负责人见[P02](tasks.md#p02)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [button-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button-group/button-group.tsx) | ui | CompactSpace、命令按钮、菜单与共享装饰 | 首次进入原位淡入，A→B→C→B 高亮随焦点或指针，箭头锚点稳定；预留文字切换时各段不挤动。 | — |

<a id="p03"></a>

## P03 · 状态按钮、图标形变与撤销

验收负责人见[P03](tasks.md#p03)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [action-button](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/action-button/action-button.tsx) | ui | [Arc ActionButton](../../modules/arc-controls/design.md) | 按钮内呈现等待和成功，失败后可重试，执行中重复按压只提交一次。 | — |
| [copy-button](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/copy-button/copy-button.tsx) | ui | Button 与 TopLevel 剪贴板 | 复制成功、拒绝和第二次触发有各自反馈，回执与实际剪贴板一致。 | — |
| [action-swap](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/action-swap/action-swap.tsx) | ui | 动作内容槽与命令 | 文字或图标换成下一动作，切换中再次操作时可访问名称与实际命令一致。 | — |
| [confirm-morph](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/confirm-morph/confirm-morph.tsx) | ui | 内联确认、进度与撤销组合 | 原位置执行确认、取消、等待、成功与撤销，焦点与当前可用命令同步。 | — |
| [icon-morph](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/icon-morph/icon-morph.tsx) | ui | 可逆图元与图标按钮 | 菜单转关闭等已导出图标按源清单重放；中途反向无残影，名称与状态同步。 | — |

<a id="p04"></a>

## P04 · 分裂、浮动与展开工具组

验收负责人见[P04](tasks.md#p04)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [split-button](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/split-button/split-button.tsx) | ui | SplitButton 双目标 | 主区执行默认操作，箭头列出替代项；Esc 归还焦点，测量锚点稳定。 | — |
| [floating-button-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/floating-button-group/floating-button-group.tsx) | ui | 独立命令按钮＋浮动工具条 | 从一个按钮移向相邻按钮，单个高亮连续移动；按住后只作用到当前命令。 | `tooltip` |
| [expanding-button-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/expanding-button-group/expanding-button-group.tsx) | ui | 图标按钮＋内容宽度过渡 | 指针和键盘进入后当前标签展开、相邻项让位，移出与确认均可收束。 | — |

<a id="p05"></a>

## P05 · 四种主题切换呈现

验收负责人见[P05](tasks.md#p05)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [theme-switch](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/theme-switch/theme-switch.tsx) | ui | 主题管理器与外观切换示例 | 由同一入口提供原有四种变体；默认 reveal 提交新外观一次并清理揭示层。 | `button` |
| [theme-switch-eclipse](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/theme-switch/theme-switch.tsx) | ui | 同一外观切换实现的 eclipse 变体 | 暗转亮、亮转暗均可重放，遮蔽交错与目标外观一致。 | `button` |
| [theme-switch-split](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/theme-switch/theme-switch.tsx) | ui | 同一外观切换实现的 split 变体 | 从中央接缝展开，最终只保留当前外观。 | `button` |
| [theme-switch-rise](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/theme-switch/theme-switch.tsx) | ui | 同一外观切换实现的 rise 变体 | 新外观向上揭示，减少模式直接呈现可辨识的终态。 | `button` |

<a id="p06"></a>

## P06 · 长按、滑动行与反应

验收负责人见[P06](tasks.md#p06)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [hold-to-confirm](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/hold-to-confirm/hold-to-confirm.tsx) | ui | 按住确认按钮、时间进度 | 提前松开或失焦撤销；达到阈值仅提交一次，键盘也可完成。 | — |
| [swipe-actions](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/swipe-actions/swipe-actions.tsx) | ui | 列表行、拖动和等价菜单 | 横向拖动显露行命令；取消和纵向滚动可恢复，桌面菜单能执行同一动作。 | — |
| [reactions](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/reactions/reactions.tsx) | ui | 反应按钮组与计数呈现 | 切换反应更新选中及计数，快速反向后数值与业务状态一致。 | — |

<a id="p07"></a>

## P07 · 下拉、上下文及账户菜单

验收负责人见[P07](tasks.md#p07)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [dropdown-menu](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/dropdown-menu/dropdown-menu.tsx) | ui | DropdownButton、MenuFlyoutPresenter | 点击与键盘打开，移动、选择、关闭和焦点返回正确，翻转后入场方向匹配。 | — |
| [context-menu](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/context-menu/context-menu.tsx) | ui | ContextMenu 与目标对象 | 右键和键盘调出菜单，命令作用于原对象，移开或 Esc 后释放捕获。 | — |
| [user-menu](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/user-menu/user-menu.tsx) | ui | 头像触发器、账户菜单、主题选择 | 账户动作、主题切换和关闭可操作；窄窗口采用明确的桌面布局与焦点返回。 | — |

<a id="p08"></a>

## P08 · Dialog、Drawer 与上下文浮层

验收负责人见[P08](tasks.md#p08)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [dialog](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/dialog/dialog.tsx) | ui | Dialog 的表面和遮罩 | 开闭分别采样透明度与缩放；进入中关闭再打开只保留最新宿主并返还焦点。 | — |
| [drawer](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/drawer/drawer.tsx) | ui | Drawer 与遮罩 | 从边缘展开，关闭中重开可接管，背景交互和键盘关闭符合模态设置。 | — |
| [popover](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/popover/popover.tsx) | ui | FlyoutHost 与锚定表面 | 靠边触发并翻转，方向、缩放原点和锚点吻合；关闭中重开不被旧回调卸载。 | — |
| [tooltip](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/tooltip/tooltip.tsx) | ui | ToolTip | 鼠标延迟进入和组间快速切换可区分，键盘可触发，离开后消失。 | — |
| [bottom-sheet](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/bottom-sheet/bottom-sheet.tsx) | ui | 底部面板、拖动和高度停靠点 | 在预览高度与完整高度之间拖动，内容滚动与面板拖动可区分，Esc 可退出。 | — |
| [hover-card](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/hover-card/hover-card.tsx) | ui | 悬停／聚焦预览浮层 | 指针从触发器进入内容时仍可操作，焦点离开或取消后关闭。 | — |

<a id="p09"></a>

## P09 · 展开、导航、分隔与滚动容器

验收负责人见[P09](tasks.md#p09)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [accordion](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/accordion/accordion.tsx) | ui | Collapse／Expander | 公开配置下展开、收起；中途反向仍能到正确高度，键盘保持在对应标题。 | — |
| [tabs](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/tabs/tabs.tsx) | ui | TabControl、TabStrip 指示器 | 换页后页签、焦点、活动指示器一致；键盘可遍历。 | — |
| [breadcrumb](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/breadcrumb/breadcrumb.tsx) | ui | Breadcrumb 与导航命令 | 点击祖先返回对应层级，当前项语义清晰，窄宽布局仍可导航。 | — |
| [resizable-panels](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/resizable-panels/resizable-panels.tsx) | ui | SplitView／Splitter 与尺寸约束 | 拖动分隔条只改变相邻可调尺寸，到最小值停止；键盘入口及焦点可用。 | — |
| [scroll-area](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/scroll-area/scroll-area.tsx) | ui | ScrollViewer、滚动条与边缘渐隐 | 只有溢出时出现对应滚动提示；原尺寸下验证滚动条、裁切与嵌套边界滚动。 | — |
| [expandable-text](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/expandable-text/expandable-text.tsx) | ui | 文本截断与测量呈现 | 溢出时出现展开动作，展开／收起平滑；短文本没有多余入口。 | — |

<a id="p10"></a>

## P10 · 基础编辑与搜索

验收负责人见[P10](tasks.md#p10)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/input/input.tsx) | ui | LineEdit 与表单标签 | 输入、占位、错误和禁用走真实输入；边框焦点不改变布局。 | — |
| [textarea](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/textarea/textarea.tsx) | ui | TextArea | 多行编辑与错误提示可操作，换行及滚动区域与文字位置稳定。 | — |
| [number-field](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/number-field/number-field.tsx) | ui | NumericUpDown | 输入、步进及边界禁用一致，超界处理采用同一生效值。 | — |
| [password-field](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/password-field/password-field.tsx) | ui | 可显隐文本输入 | 切换明文与掩码保持值和编辑位置；错误和禁用可辨。 | — |
| [search-field](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/search-field/search-field.tsx) | ui | SearchEdit | 搜索、清除与键盘再次输入时焦点稳定，清除状态及时反馈。 | — |
| [tag-input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/tag-input/tag-input.tsx) | ui | 输入槽和可删除 Tag | 以分隔输入创建标签，键盘回退／删除后焦点归位。 | — |
| [inline-edit](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/inline-edit/inline-edit.tsx) | ui | 文本显示与 LineEdit | 原位编辑、提交和 Esc 取消；原值与新值按动作同步。 | — |
| [expanding-search](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/expanding-search/expanding-search.tsx) | ui | 图标、SearchEdit 与结果层 | 激活图标后输入聚焦，搜索／选择／Esc 收回并恢复焦点。 | — |
| [password-strength](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/password-strength/password-strength.tsx) | ui | 密码输入、规则列表和强度读数 | 输入符合或撤回一条规则时，分级与文字同时更新。 | — |

<a id="p11"></a>

## P11 · 格式化、拖调及快捷键录入

验收负责人见[P11](tasks.md#p11)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [phone-input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/phone-input/phone-input.tsx) | ui | 国家选择与格式化输入 | 换国家和输入号码时光标可用，展示格式与输出 E.164 值分别验证。 | — |
| [money-input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/money-input/money-input.tsx) | ui | 币种输入及小单位数值模型 | 分组、粘贴、切换币种与舍入后，显示和最小货币单位一致。 | — |
| [scrub-input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/scrub-input/scrub-input.tsx) | ui | 数字编辑器与标签拖动 | 拖标签调值，直接键入算式或单位后解析；无效输入有可恢复状态。 | — |
| [shortcut-recorder](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/shortcut-recorder/shortcut-recorder.tsx) | ui | 桌面键事件与快捷键编辑器 | 录入组合、冲突提示、清除和查找可用，平台修饰键按实际宿主显示。 | — |

<a id="p12"></a>

## P12 · 选择、按键检索与多选

验收负责人见[P12](tasks.md#p12)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [select](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/select/select.tsx) | ui | Select 及选择浮层 | 键盘打开、定位、选择和关闭，显示值与选中项一致。 | — |
| [combobox](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/combobox/combobox.tsx) | ui | ComboBox／AutoCompleteSearchEdit | 过滤、上下移动、确认和无匹配状态可重放。 | — |
| [multi-select](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/multi-select/multi-select.tsx) | ui | Select 多选与标签 | 追加、移除、清空选项，收起再打开仍与绑定集合一致。 | — |
| [morph-select](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/morph-select/morph-select.tsx) | ui | Select 触发器与形变浮层 | 从触发器揭示列表；键入定位、选中与反向关闭后锚点稳定。 | — |
| [chip-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/chip-group/chip-group.tsx) | ui | 筛选标签组 | 多条件选择和取消能清晰反映到筛选值，宽度变化不遮挡其他项。 | — |

<a id="p13"></a>

## P13 · 勾选、开关、评分和分段选择

验收负责人见[P13](tasks.md#p13)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [checkbox](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/checkbox/checkbox.tsx) | ui | CheckBox | 指针／Space 切换选中态，勾形、焦点和禁用态一致。 | — |
| [switch](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/switch/switch.tsx) | ui | ToggleSwitch | 记录 42×24 轨道、18 DIP 滑块、伸展和行程；程序改值与用户释放各只触发一次对应序列。 | — |
| [radio-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/radio-group/radio-group.tsx) | ui | RadioButtonGroup | 方向键切换单选值，组内始终只有有效的活动项。 | — |
| [segmented-control](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/segmented-control/segmented-control.tsx) | ui | Segmented | 由指针和键盘切换视图，指示器移动到实际选项矩形。 | — |
| [rating](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/rating/rating.tsx) | ui | Rate | 悬停预览、提交与离开后读回有效评分，键盘能完成选择。 | — |
| [radio-cards](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/radio-cards/radio-cards.tsx) | ui | 单选组及卡片模板 | 卡片含价格、说明，选择环跟随焦点和有效值。 | — |
| [toggle-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/toggle-group/toggle-group.tsx) | ui | OptionButtonGroup／独立可切换按钮 | 单选指示在选项间移动，多选可并存；相邻边界和键盘语义正确。 | — |

<a id="p14"></a>

## P14 · 日期、时间与区间

验收负责人见[P14](tasks.md#p14)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [calendar](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/calendar/calendar.tsx) | ui | Calendar | 跨月浏览后选择日期，今天、选中和禁用日期明确。 | — |
| [date-picker](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/date-picker/date-picker.tsx) | ui | DatePicker 与 Calendar | 打开时定位已有值，选择、取消和键盘关闭各自同步到输入。 | `calendar` |
| [time-picker](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/time-picker/time-picker.tsx) | ui | TimePicker | 通过键盘或面板选择时分，取消保留原值。 | — |
| [date-range-picker](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/date-range-picker/date-range-picker.tsx) | ui | RangeDatePicker、双月与预设 | 跨月选择起止日期，预设改值后范围高亮与两个端点同步。 | — |

<a id="p15"></a>

## P15 · 滑块、直方图区间和标尺

验收负责人见[P15](tasks.md#p15)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [slider](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/slider/slider.tsx) | ui | Slider、范围滑块 | 拖动和键盘步进，填充范围与值一致，双端顺序有效。 | — |
| [elastic-slider](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/elastic-slider/elastic-slider.tsx) | ui | 已有 Slider 语义＋弹性呈现 | 拉过边界时视觉伸展、松开回弹，提交值仍在范围；刻度吸附与标签可重放。 | — |
| [range-histogram-slider](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/range-histogram-slider/range-histogram-slider.tsx) | ui | 双端选择与直方图 | 拖两个端点后分箱高亮与数值一致，边沿吸附后范围有效。 | — |
| [ruler-slider](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/ruler-slider/ruler-slider.tsx) | ui | 标尺绘制、固定指针与滚动 | 拖／释放后按刻度停靠；快速反向时读数跟随实际停靠位置。 | — |

<a id="p16"></a>

## P16 · 颜色编辑、提交与渐变桌面扩展

验收负责人见[P16](tasks.md#p16)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [color-picker](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/color-picker/color-picker.tsx) | ui | ColorPicker、面板与颜色提交模型 | 从色块揭示编辑面板，调 alpha、格式、保存色及对比读数；采色按平台能力核验，确认与取消互不混淆。 | `text-morph` |

<a id="p17"></a>

## P17 · 身份、徽标、卡片与空态

验收负责人见[P17](tasks.md#p17)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [avatar](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/avatar/avatar.tsx) | ui | Avatar | 首次加载、缓存命中、失败回退及对应尺寸；状态标记不盖住内容。 | — |
| [avatar-group](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/avatar-group/avatar-group.tsx) | ui | AvatarGroup | 重叠人像、溢出数量和可访问名称随集合变化。 | `avatar` |
| [badge](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/badge/badge.tsx) | ui | Badge／Tag 状态外观 | 数字或文字徽标在相邻内容旁对齐，浅深色都可辨。 | — |
| [card](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/card/card.tsx) | ui | Card 与媒体／操作槽 | 悬停抬升、查看详情及退出后回到同一张卡片。 | — |
| [expandable-card](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/expandable-card/expandable-card.tsx) | ui | Card、展开内容呈现 | 打开详细内容和中途收起，父布局得到正确最终高度。 | — |
| [empty-state](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/empty-state/empty-state.tsx) | ui | Empty、说明与恢复命令 | 无数据与恢复动作可重放，执行后切换到真实内容。 | — |

<a id="p18"></a>

## P18 · 树、列表筛选与数据表

验收负责人见[P18](tasks.md#p18)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [tree-view](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/tree-view/tree-view.tsx) | ui | TreeView | 折叠、展开、方向键与选择均绑定到稳定节点。 | — |
| [pagination](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/pagination/pagination.tsx) | ui | Pagination | 首次、末页、翻页与超界修正，禁用及当前页准确。 | — |
| [filter-toolbar](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/filter-toolbar/filter-toolbar.tsx) | ui | 集合视图、筛选输入与重置 | 应用及清除条件后，结果、筛选项和计数同步。 | — |
| [sortable-data-table](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/sortable-data-table/sortable-data-table.tsx) | ui | DataGrid 的 Arc 主题 | 排序含重复值的数据并滚动回收行，选择随主键、表头与列对齐。 | — |
| [tree-table](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/tree-table/tree-table.tsx) | ui | 树形行投影＋DataGrid | 展开懒加载子项，层级内排序和三态勾选；收起重开不丢选择。 | `checkbox` |

<a id="p19"></a>

## P19 · 消息、进度与持续反馈

验收负责人见[P19](tasks.md#p19)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [alert](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/alert/alert.tsx) | ui | Alert | 状态图标、文字、操作及可关闭变体在关闭后正确重排。 | — |
| [toast](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/toast/toast.tsx) | ui | Message／NotificationCard | 触发、停留、退出，重复触发按实际队列管理。 | — |
| [progress](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/progress/progress.tsx) | ui | ProgressBar | 确定进度更新到完成，文字与条形同步。 | — |
| [skeleton](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/skeleton/skeleton.tsx) | ui | Skeleton 与专用持续渲染 | 验证预留空间、有限脉冲、减少模式及离页停止。 | — |
| [toast-stack](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/toast-stack/toast-stack.tsx) | ui | 通知栈与焦点／悬停扩展 | 多条反馈展开、逐一移除、收回，命中仍指向正确卡片。 | — |
| [usage-meter](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/usage-meter/usage-meter.tsx) | ui | 分段进度条和额度明细 | 各段数值与总量相符，接近上限时文字与视觉共同提示。 | — |
| [onboarding-checklist](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/onboarding-checklist/onboarding-checklist.tsx) | ui | 清单、进度与折叠 | 完成／撤销步骤后，完成数、进度与折叠摘要同步。 | — |
| [stepper](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/stepper/stepper.tsx) | ui | Steps | 前进、回退后当前、已完成和未完成步骤一致。 | — |
| [cookie-consent](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/cookie-consent/cookie-consent.tsx) | ui | 消息条、偏好 Switch 和重开动作 | 打开偏好、保存、收起并重新打开；示例选择可重放。 | `button`、`switch` |
| [announcement-bar](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/announcement-bar/announcement-bar.tsx) | ui | 公告条、轮播与倒计时 | 切换、暂停或按原例关闭，布局平滑收束，离页计时停止。 | — |

<a id="p20"></a>

## P20 · 结构化内容、编辑器和笔迹

验收负责人见[P20](tasks.md#p20)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [code-block](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/code-block/code-block.tsx) | ui | 等宽代码视图、复制动作 | 保留缩进和换行，复制到剪贴板的文本与展示内容一致。 | `copy-button` |
| [json-viewer](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/json-viewer/json-viewer.tsx) | ui | 树、搜索、分页与复制命令 | 搜索深层键，展开长数组分页，复制值和路径可还原到该节点。 | — |
| [mention-input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/mention-input/mention-input.tsx) | ui | Mentions／TextArea 与弹层 | 在光标处选择用户／频道，原子删除提及项，输入法组合期间不误提交。 | — |
| [rich-text-editor](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/rich-text-editor/rich-text-editor.tsx) | ui | 可复用编辑器适配＋浮动工具栏 | 选择文本、Markdown 快捷方式、斜线菜单及 HTML／Markdown 导出经同一文档模型回读。 | — |
| [signature-pad](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/signature-pad/signature-pad.tsx) | ui | 指针采样、笔迹绘制与导出 | 快慢笔画宽度不同，撤销／重放后 PNG、SVG 导出能打开且笔迹一致。 | — |

<a id="p21"></a>

## P21 · 滚动数字、计时与指标

验收负责人见[P21](tasks.md#p21)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [animated-counter](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/animated-counter/animated-counter.tsx) | ui | Statistic／数字呈现 | 递增、递减、位数变化和中途改值后读数准确。 | — |
| [metric-card](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/metric-card/metric-card.tsx) | ui | Card、Statistic 与趋势 | 更新指标、单位和趋势，动画结束可读到真实新值。 | `animated-counter` |
| [billing-toggle](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/billing-toggle/billing-toggle.tsx) | ui | 计费周期选项、滚动价格 | 月付年付切换后周期、节省标记和金额同步。 | `animated-counter` |
| [countdown](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/countdown/countdown.tsx) | ui | 单调时间驱动的倒计时视图 | 滚动数字跨分钟与归零后切换活动状态一次，退出停表。 | — |

<a id="p22"></a>

## P22 · 文字进入、形变与扫光

验收负责人见[P22](tasks.md#p22)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [text-reveal](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/text-reveal/text-reveal.tsx) | ui | 文字分段与进入过渡 | 按原分段节奏进入，可重放，减少模式直接可读。 | — |
| [in-view-title](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/in-view-title/in-view-title.tsx) | ui | 可见性观察与标题模板 | 进入实际滚动视口后触发，滚出／重挂载按原规则处理。 | — |
| [text-morph](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/text-morph/text-morph.tsx) | ui | 文字字形呈现与宽度接管 | 不同长度和快速替换后只朗读当前值，终态宽度正确。 | — |
| [text-shimmer](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/text-shimmer/text-shimmer.tsx) | ui | 文字遮罩与持续呈现 | 工作状态扫光、停止及减少模式保留可读静态文字。 | — |
| [slot-text](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/slot-text/slot-text.tsx) | ui | 数字／字符滚轮与裁切 | 多列错峰滚动至目标；快速重入、负数或文本适用案例不留旧列。 | — |

<a id="p23"></a>

## P23 · 紧凑图表、基础图表及热图

验收负责人见[P23](tasks.md#p23)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [sparkline](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/sparkline/sparkline.tsx) | ui | 紧凑图表绘制 | 数据变化后趋势路径、端点正确，嵌在指标旁保持清晰。 | — |
| [gauge](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/gauge/gauge.tsx) | ui | 仪表刻度与数值呈现 | 边界、区间和当前值的角度一致，变化后终态准确。 | — |
| [bar-chart](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/bar-chart/bar-chart.tsx) | ui | 分类柱与探查 | 指针逐柱移动显示对应类目与数值，数据切换后对齐。 | — |
| [activity-heatmap](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/activity-heatmap/activity-heatmap.tsx) | ui | 日期格与强度色阶 | 跨月及空值与实际日期对应，焦点或指针能读取当日数值。 | — |
| [line-chart](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/line-chart/line-chart.tsx) | ui | 多序列路径、图例和十字线 | 切时间范围、开关系列、移动十字线，图例与读数一致。 | — |
| [donut-chart](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/donut-chart/donut-chart.tsx) | ui | 扇区、中心数字和选择 | 切换数据集及活动扇区，弧段与中心数值同步。 | — |

<a id="p24"></a>

## P24 · 分布、刷选、层级和前后对照图

验收负责人见[P24](tasks.md#p24)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [streamgraph](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/streamgraph/streamgraph.tsx) | ui | 堆叠流图、基线和系列隔离 | 改范围或隔离某层后，截面数值与原数据一致。 | — |
| [brush-chart](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/brush-chart/brush-chart.tsx) | ui | 主视图和概览刷选 | 移动／缩放两端手柄后主图域及事件读数同步。 | — |
| [ridgeline](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/ridgeline/ridgeline.tsx) | ui | 分布脊线与分位数探查 | 切数据集、聚焦一条脊线后曲线和分位数来自同一组数据。 | — |
| [treemap](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/treemap/treemap.tsx) | ui | 矩形树图、层级钻取与面包屑 | 进入子树、切指标、返回父级后面积与层级保持正确。 | — |
| [waffle-chart](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/waffle-chart/waffle-chart.tsx) | ui | 百分比单元格布局 | 切数据时单元格重分配到正确分组，总量与舍入口径一致。 | — |
| [slope-chart](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/slope-chart/slope-chart.tsx) | ui | 前后双轴排序与连线 | 更换数据后两端顺序、数值和连线仍属于同一对象。 | — |

<a id="p25"></a>

## P25 · 重排、媒体与讨论时间线

验收负责人见[P25](tasks.md#p25)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [reorderable-list](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/reorderable-list/reorderable-list.tsx) | ui | ListBox／ListView、拖放与排序命令 | 拖动重排后模型次序一致，取消复位，键盘可完成等价操作。 | — |
| [image-compare](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/image-compare/image-compare.tsx) | ui | 两图裁切、分隔把手 | 拖动及键盘改变分界，图片共用同一对齐参考。 | — |
| [carousel](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/carousel/carousel.tsx) | ui | Carousel | 拖动、甩动及箭头导航后索引／焦点一致，边界行为可重放。 | — |
| [card-stack](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/card-stack/card-stack.tsx) | ui | 叠卡、抛出与撤销 | 抛走当前卡、快速撤销后回到同一身份且层序正确。 | — |
| [timeline](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/timeline/timeline.tsx) | ui | Timeline 与分日数据 | 跨日、追加项目后分组与时间顺序准确。 | — |
| [chat-thread](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/chat-thread/chat-thread.tsx) | ui | 消息列表、反应和附件输入 | 分组消息、已读、输入中、附件及反应在本地样例中可重放。 | — |
| [comment-thread](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/comment-thread/comment-thread.tsx) | ui | 嵌套评论、引用与编辑 | 回复、提及、编辑、解决／恢复沿稳定评论身份生效。 | — |

<a id="p26"></a>

## P26 · 文件拖入与原生选择

验收负责人见[P26](tasks.md#p26)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [file-dropzone](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/file-dropzone/file-dropzone.tsx) | ui | UploadDropZone、文件选择与校验 | 拖入、拖离、拒绝或接收文件；原生选择器取消不创建任务。 | — |

<a id="b01"></a>

## B01 · 工作区命令、通知、上传与验证码

验收负责人见[B01](tasks.md#b01)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [command-palette](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/command-palette/command-palette.tsx) | block | SearchEdit、分组列表、命令浮层 | 过滤并以方向键移动高亮；Enter 执行；有查询时 Esc 清空，再次 Esc 关闭。 | — |
| [notification-center](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/notification-center/notification-center.tsx) | block | 头像、分组列表、Drawer | 展开分组、标已读并返回后，计数与行身份一致。 | `avatar` |
| [file-upload](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/file-upload/file-upload.tsx) | block | Upload、多文件列表与任务模型 | 约束校验、并行进度、失败／重试及取消可重放，示例传输保留在本地。 | — |
| [otp-input](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/otp-input/otp-input.tsx) | block | OtpLineEdit 与验证状态 | 整串粘贴、逐格输入、删除及键盘移动，提交值正确。 | — |

<a id="b02"></a>

## B02 · 登录、注册与验证流程

验收负责人见[B02](tasks.md#b02)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [signup-form](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/signup-form/signup-form.tsx) | block | Form、密码强度、勾选与确认 | 展示输入校验、强度、条款与完成态，错误时返回相关字段。 | `button`、`checkbox`、`input`、`password-field` |
| [sign-in](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/sign-in/sign-in.tsx) | block | Email、OTP 与账户卡片 | 从输入邮箱、验证码到进入账户的本地流程，取消和重试可恢复。 | `avatar`、`button`、`input`、`otp-input` |
| [login-centered](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/login-centered/login-centered.tsx) | block | 登录卡、通行密钥示例及 OTP 回退 | 重放 passkey 场景和邮箱回退状态，演示适配器明确标记模拟结果。 | `button`、`input`、`otp-input` |

<a id="b03"></a>

## B03 · 方案比较、更新流与工作区摘要

验收负责人见[B03](tasks.md#b03)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [plan-comparison](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/plan-comparison/plan-comparison.tsx) | block | 计费切换与方案比较表 | 切换周期后表内数字同步，所选方案清晰。 | `button`、`segmented-control`、`switch` |
| [changelog-feed](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/changelog-feed/changelog-feed.tsx) | block | 分月变更流、筛选和复制 | 按月浏览、筛选、原位展开并复制对应版本内容。 | `copy-button` |
| [page-header](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/page-header/page-header.tsx) | block | 工作区头部、页签和计数 | 滚动后折叠到紧凑头部，活动页签及计数保持一致。 | `animated-counter`、`avatar`、`avatar-group`、`badge`、`button`、`progress` |
| [empty-states](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/empty-states/empty-states.tsx) | block | Empty 与四个插画状态 | 切换四种空状态，插画、说明及恢复动作同步。 | `button` |
| [comparison-table](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/comparison-table/comparison-table.tsx) | block | 对比 DataGrid、固定表头 | 横纵滚动后表头与高亮列对齐；窄窗提供仍可读取的列。 | — |

<a id="b04"></a>

## B04 · 桌面欢迎页、导航与统计展示

验收负责人见[B04](tasks.md#b04)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [logo-marquee](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/logo-marquee/logo-marquee.tsx) | block | 可暂停的标记序列 | 连续移动、暂停、恢复及减少模式可读且离页释放。 | `button` |
| [site-header](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/site-header/site-header.tsx) | block | 桌面工作区导航、菜单与滚动 | 滚动转为实底、切活动导航、键盘开合菜单，窄窗入口保留。 | `segmented-control` |
| [site-footer](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/site-footer/site-footer.tsx) | block | 链接分组、订阅与品牌页脚 | 布局变体及订阅反馈可操作，焦点次序符合阅读顺序。 | `button`、`segmented-control` |
| [hero-section](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/hero-section/hero-section.tsx) | block | 入口大图、指标与流程图的组合 | 重放看板、工作流和排版三种入口；可追踪示例指标与事件。 | `avatar`、`button`、`copy-button`、`line-chart`、`segmented-control`、`sparkline` |
| [stats-band](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/stats-band/stats-band.tsx) | block | 统计条与迷你趋势图 | 进入视口数字上升，指针显示上下文，最终数值可核对。 | `segmented-control` |
| [cta-section](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/cta-section/cta-section.tsx) | block | 行动区、设置卡和可关闭横幅 | 重放三个原例的动作、完成及关闭，结束释放持续工作。 | `button`、`segmented-control` |

<a id="b05"></a>

## B05 · 帮助、内容阅读与联系订阅

验收负责人见[B05](tasks.md#b05)。

| 上游身份 | 类别 | AtomUI 承载 | 代表性验收 | 其他内部引用 |
| --- | --- | --- | --- | --- |
| [faq-section](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/faq-section/faq-section.tsx) | block | 折叠条目、主题导航和搜索 | 切主题并搜索，展开命中项且高亮与关键字一致。 | `search-field`、`segmented-control` |
| [contact-section](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/contact-section/contact-section.tsx) | block | 校验表单、联系方式与时区 | 本地提交显示确认，支持渠道与地点时间按数据可核对。 | `avatar`、`button`、`copy-button`、`input`、`segmented-control`、`textarea` |
| [blog-grid](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/blog-grid/blog-grid.tsx) | block | 文章集合、分类、分页与阅读视图 | 筛选翻页、就地打开文章，再返回原筛选位置。 | — |
| [newsletter-signup](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/blocks/newsletter-signup/newsletter-signup.tsx) | block | 邮箱输入与期刊叠卡 | 地址校验、提交反馈与新期刊加入前端的运动可重放。 | `animated-counter`、`segmented-control`、`switch` |
