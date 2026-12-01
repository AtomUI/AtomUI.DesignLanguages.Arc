# Arc 动效实现设计

**状态**　实现设计稿，待评审

**基线**　AtomUI 6.3.1、Avalonia 12.2.0、arc-library `8302b52`

**所有者**　语言核心提供时序与默认定义，控件主题包提供模板目标及绑定，现有控件和播放器管理输入、状态及请求生命周期。[总体架构](../../architecture/overview.md) · [子模块索引](../overview.md)

## 1. 执行路径与扩展落点

| 触发用途 | 配置与调用 | 真实目标／所有者 |
| --- | --- | --- |
| 指针悬停、有效颜色随状态改变 | Arc 规则填入 owner 的 Token，ControlTheme 通过 `TokenTransitions` 取得 duration 和 easing。 | 控件背景、文字或边框。状态 Setter 发布终值；过渡只影响呈现。 |
| 接受一次按压手势 | 语言的 `GetInteractionEffect(owner, variant)` 选择效果；`OnPressStarted` 读取本次尺寸并用 `PlayOnSurface` 播放。 | 普通按钮表面；控件和 Host 拥有按压、完成、取消和释放。定位锚点可以在对应表面设置 `InteractionEffect.None`。 |
| 弹层、遮罩、内容展开 | `MotionResource` 按槽位解析，语言的 `MotionScheme.TryGetMotion` 提供 `AbstractMotion`。模板/控件继续使用现有 OpenMotion、CloseMotion 等入口。 | 弹层表面、独立遮罩或支持布局能力的目标；是否打开、关闭及返还焦点由原控件负责。 |
| 标签、共享高亮 | 模板拥有的目标消费平移、缩放、透明度或类型化属性通道。当前内容与退出内容在不同视觉上播放；父布局只接收当前显示宽度。 | 内容呈现器或组内装饰层；业务 ViewModel 只发布内容、忙碌或选择状态。 |
| 持续旋转与脉冲 | 复用控件的持续指示部件，由可见性、忙碌状态和偏好控制启停。 | 指示器本身。有限的淡入退出与持续旋转分别释放，空闲时不安排帧工作。 |

`ArcMotionScheme` 等 Arc 名称为拟实现类型。一个候选布局是语言核心内维护时序表、采样缓动和 Arc 默认方案；桌面主题包内按 Button、命令组、Popup 组织目标选择与模板资源。每个视觉属性在一个时段内只交给一条播放路径，以避免 AXAML Transition 与显式动画互相写入。同一表面的 opacity 与 scale 可由一个 Motion 声明；需要异长通道时使用合法的并行子段。不同视觉的播放由模板实例协调，不共享全局控件引用。[反馈协议](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/InteractionEffects/InteractionEffect.cs) · [槽位解析](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/MotionScheme.cs) · [AXAML 动效资源](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Popup/MotionResourceExtension.cs) · [过渡 Token](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Theme/Resources/TokenTransitions.cs)

## 2. 时序、缓动与标定

| Arc 预设 | 固定参考 | 桌面表达 |
| --- | --- | --- |
| instant／fast／exit／standard／considered | 120／160／180／240／480 ms | 发布到对应的生效 Token，组件专有的 100 或 130 ms 退出单独保留。颜色过渡通常选 fast。 |
| enter／standard／exit／inOut | CSS Bézier 分别为 (.16,1,.3,1)、(.22,1,.36,1)、(.7,0,.84,0)、(.65,0,.35,1) | 使用有对应控制点的 spline easing。对比参考时以输入时间求 Bézier 的输出。 |
| CSS spring | `linear(...)` 共 37 个等距采样点，配套 580 ms | 在相邻采样点之间线性插值，起点 0、终点 1。以表中各节点和相邻中点验证；保留它与其他弹簧预设的区分。 |
| snappy／smooth／morph | visualDuration 为 0.26／0.40／0.42 秒，bounce 均为 0 | 分别用于按压释放／面板和布局／内容宽度。提取参考轨迹，用有限 easing＋经标定的时长表达；记录接近目标、稳定与中断时的差异。 |
| responsive／gentle | stiffness／damping 为 520／44、340／34 | 只有参考组件实际使用时才引入。记录质量、初速度及终止条件后，才把物理参数转换给桌面求解器。 |

CSS 采样曲线可以按定义精确复现。React Motion 的 visualDuration 表达主要运动完成的感知时间，播放器截止时间和中途接管速度需要另行观测。初版近似曲线在评审中标注“近似”，采样记录可区分单次外形匹配与连续交互匹配。[Arc 共享预设](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/motion-tokens.ts) · [CSS 原始样本](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/foundation.css)

`ArcMotionPresets` 提供以上时长、独立 spline 和 37 点 CSS spring。全局进出由 `MotionDurationEnter`、`MotionDurationLeave` 及其 easing 表达，短状态过渡读取 `StateTransitionDurationFast`，按压读取 `StateTransitionDurationPress`。与宿主相关的通道沿用 AtomUI `MotionSlot`，包括 `DialogOpen/Close`、`OverlayMaskOpen/Close`、`PopoverOpen/Close`、`DropdownOpen/Close`、`SelectOpen/Close`、`TooltipOpen/Close`、子菜单及导航菜单进出。Drawer、Inline、Message 和 Notification 的槽位由对应任务验证。按钮内容和组内矩形由其自身有限通道驱动。

## 3. Button 的通道和状态

### 3.1 按下、释放与锚点

正常按压从当前缩放开始。以 DIP 读取 `InteractionEffectStartContext.Size.Width`，对 (0,48]、(48,220]、(220,+∞) 分别选 0.96、0.97、0.985；未得有效宽度时采用普通档。指针按下使用 instant 和 standard 曲线，释放回到 1，采用 snappy。Space 遵循控件的按键会话，Enter 按原生激活时机处理；不补造第二次 Click。失焦、丢失捕获、转入忙碌或移除时由会话撤销或释放。控件的业务动作与按压呈现各有完成信号。[Arc Button](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.tsx) · [AtomUI 内置效果](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/InteractionEffects/PressScaleInteractionEffect.cs) · [反馈宿主](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/InteractionEffects/InteractionEffectHost.cs)

按压基线适用于普通 Button。SplitButton 主动作区和菜单箭头必须是不同的有效目标；按下主动作区时按整枚 SplitButton 的总宽度整体缩放，两端边缘与接缝保持齐平，只有主区切换按压色；菜单箭头作为测量锚点不做缩放，仅保留按压色。对于由普通 Button 组成的自定义触发器，组合公开声明其锚点用途；不根据当前窗口中是否恰好出现 Popup 猜测角色。按钮组有自己的尺寸与按压参数，依其源页复核。

Arc 的普通按钮从语言作用域获得按压反馈。标准 SplitButton 的 Arc 模板给主、次子按钮均设置 `InteractionEffect.None` 以避免分段错位，并由 `ArcSplitButtonPress` 在主动作按下时对整枚 `SplitButton` 执行与总宽度分档一致的整体缩放，下拉图标按弹层开合状态在 0° 与 180° 之间过渡。自定义 SplitButton 模板可以通过 `ArcSplitButtonStyles.CreateAnchorStyle()` 接入次按钮的锚点样式。普通按钮作为自定义弹层锚点时可使用 `InteractionEffect.SetEffect(anchor, InteractionEffect.None)`。[M02 验收](../../planning/arc-desktop/tasks.md#m02)

### 3.2 保存、保宽与换词

```mermaid
sequenceDiagram
    participant U as 桌面用户
    participant B as AtomUI Button
    participant D as 文档命令
    participant T as Arc 按钮模板
    U->>B: 键盘激活
    B->>D: 提交一次保存
    D-->>B: IsLoading 生效
    B-->>T: 保留内容占位，显示居中指示器
    D-->>B: 业务完成，发布最新内容和忙碌状态
    B-->>T: 测量新标签，提交本次呈现请求
    T-->>T: 宽度过渡，文本交叉淡化，清理退出层
```

1. **测量。** 首帧使用内容自然尺寸。标签标识或可重现的图标内容变化时，在当前字体、字距、边框、padding 和可用宽度下测量新内容；旧内容退出布局流。保存“自然目标宽度”和“当前呈现宽度”两个值，避免把动画中的中间宽度当作下一次自然测量输入。容器变宽、DPI 或字体改变时直接重新布局。
2. **进入忙碌。** 保留活动标签的测量与可访问名称，视觉淡出；上层指示器位于内容区中心。固定基线 spinner 为 16 DIP、700 ms 一周。网络或文件工作由命令管理，播放完成不触发提交。加载状态保持输入焦点，重复激活的拦截在控件／命令契约中独立验收。
3. **替换。** 固定源码中的文字入场从 Y=2 DIP、opacity=0 到 0 DIP、1，使用 240 ms enter；退出 100 ms。纯图标可从 0.85 倍放大并淡入。宽度在可用范围内由当前呈现宽度向新自然宽度收敛；固定宽度按钮只对内部槽位布局。标签宽度影响相邻项，须改变实际布局占位。宽度动画使用专属有限数值属性或已有布局部件；避免动画直接接管应用设置的 Width 绑定。[Button 样式](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.module.css) · [Button 固定版本](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.tsx)
4. **接管。** A→B 未结束时收到 C，从当下宽度继续向 C。最多保留一个退出层，优先保证当前内容及其名称一致。每次启动记录呈现世代；旧回调只回收对应的退出视觉。若应用内容是已挂载的 Visual，直接更新单个活动实例，避免双重挂载和重复播报。
5. **释放。** 重套模板先解开旧内容通知及会话，再定位新呈现节点。刚关闭动效时立即显示最后一次发布的业务状态。临时宽度在稳定后交回正常布局，字体变化仍可触发自然测量。[现有双呈现器模板](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Controls/TransitioningContentControl/Themes/TransitioningContentControlTheme.axaml) · [模板部件约束](../desktop-controls-themes/design.md)

### 3.3 播放器组合约束

`MotionBuilder` 支持同一目标上的强类型通道和 `Property<T>`。用 `FromCurrent()` 从有效呈现值起步；自定义插值器是纯计算。并行子段分别写各自的通道，组合层使用线性时间轴，子段保留自身缓动。自定义属性通道与 Sequence／Parallel 的组合受框架限制，因此外层槽位的数值宽度、活动标签的 opacity／translate 与退出层的 opacity 分给不同目标。每个目标保留一个当前请求。对模板已有 Transition 的属性明确选定唯一写入路径。[构建器与组合限制](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/MotionBuilder.cs) · [属性通道](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/MotionPropertyChannel.cs)

## 4. 命令组、选择控件与弹层

**操作组高亮。** 组容器拥有一个不可命中、不可聚焦的高亮视觉。使用组内容坐标系内活动子项的实际 Rect；包含容器边框、滚动偏移和子项变换时，将目标转换到同一坐标系。首次进入直接就位并淡入，换项从当前 Rect 移动和变宽，离组淡出。宽度随标签收起或预留文案改变时重新获取几何，保持高亮贴合当前项。触摸高亮按下可见、抬起退出；鼠标和键盘的活动来源分别跟踪，以免鼠标静止时掩盖键盘目标。重排或离组通过稳定项标识解析目标。[参考实现](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button-group/button-group.tsx) · [AtomUI 矩形过渡](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Transitions/RectTransition.cs)

**开关滑块。** 参考轨道 42 × 24 DIP、内边距 3、滑块 18、行程 18；按住时顺行程方向延长 5 DIP，另一端锚定，松开后滑向新状态。参考滑移 visualDuration 为 0.30 秒。程序改变勾选值和用户已按压释放是两个触发序列，应避免重复伸展。优先检验真实共享模板有效的尺寸、颜色与 knob 过渡，再决定 Arc 是否需要替换模板。[Arc Switch](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/switch/switch.tsx) · [AtomUI Switch 模板](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Switch/Themes/ToggleSwitchTheme.axaml)

**Dialog 和锚定弹层。** Dialog 首轮选用已声明的 CSS 轨迹作可复测基线；React 主路径的 smooth spring 另标来源。表面入场 opacity 160 ms，位移 8→0 DIP、scale 0.96→1 采用 CSS spring 580 ms。退出从当前值到位移 4 DIP、scale 0.98、opacity 0，160 ms。遮罩单独渐入 240 ms。Popover 和菜单从锚点方向偏移 5 DIP、0.97 倍进入；退出偏移为一半，Popover 缩至 0.98、160 ms，菜单缩至 0.985、130 ms。开合依据实际 placement、翻转标志、内容和锚点边界决定方向与原点，必要时等定位完成再开播。原生窗口与窗口内 overlay 各自核对坐标转换。关闭途中重开时，仅当前会话有资格释放物理宿主。[Dialog CSS](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/dialog/dialog.module.css) · [Dialog React](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/dialog/dialog.tsx) · [Popover](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/popover/popover.module.css) · [菜单](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/dropdown-menu/dropdown-menu.module.css) · [定位上下文](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/PlacementMotionContext.cs)

## 5. 动效偏好、取消与资源释放

| 有效模式 | 按压／空间移动 | 透明度与布局 | 设置途径 |
| --- | --- | --- | --- |
| 标准 | 按用途选择 Arc 轨迹 | 使用各组件时序；稳定后回到正常布局与命中 | 当前语言与实例有效配置 |
| 减少 | 省略按压缩放、滑动和宽度弹簧 | 新宽度直接提交；参考组件若保留短淡化，可使用 instant。持续指示器显示安静而可辨识的忙碌状态。 | 设计为作用域级选择。由配置禁用按压反馈、为实际弹层槽位提供 fade 定义，语言模板按同一偏好选择内容轨迹。 |
| 关闭 | 同步到业务终态 | 跳过有限播放、停用持续帧工作，保留文案、焦点与结果 | 使用现有 `EnableMotion=false` 或具体目标的 `Motion.IsEnabled=false`，持续部件另消费相应开关。 |

`MotionScheme.TryGetMotion` 的公开输入为 slot 与 variant，不能从这个回调读取任意实例偏好。减少模式的设计入口必须真正作用到预览作用域或模板，作用域弹层使用 `MotionResource` 的显式资源覆盖；全局关闭是硬终态。系统偏好由宿主翻译；并列预览之间不共享可变静态设置。主题提交后采用框架收束机制处理当帧过渡，避免旧主题的播放继续写新模板。[有效能否播放](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/Motion.cs) · [主题提交收束](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/architecture/systems/motion/theme-commit-settle.md)

应用可用 `ArcMotion.SetMode` 设置当前元素及其后代的选择。Arc 部件用 `ResolveMode` 将这个选择与生效的主题 `EnableMotion`、目标 `Motion.IsEnabled` 合并。组件按合并后的偏好处理各自的淡化、空间与持续通道。

| 播放结果／外部变化 | 组件处理 |
| --- | --- |
| Completed | 只由仍为当前的请求发布呈现完成。WasAnimated 区分实际播放和即时终态。 |
| Superseded | 新请求接管；旧请求不能重置新宽度、清空新标签或关闭新弹层。 |
| Cancelled／Detached | 清理对应持有的视觉、绑定、取消源和订阅；重新挂载从当下状态建立呈现。 |
| NotReady | 目标尚未附着或布局未就绪；保持有效业务状态。只有仍待定位的活动弹层，在宿主就绪后由其生命周期入口重新判断。 |
| 减少模式改变／失焦／换模板 | 先确认有效状态与目标世代，再收束到允许的姿态；空闲后不保留帧订阅、被替换的视觉或模板引用。 |

[MotionResult](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/MotionResult.cs) · [MotionPlayback 的接管逻辑](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Core/Animations/Motion/Playback/MotionPlayback.cs)

## 6. 验证方法与框架扩展判据

参考端与桌面端记录相同的输入顺序、初始几何、数据、字体、缩放和动效偏好。时间以事件发生为零点，同时记录实际单调时间与呈现帧。采集起点、一个或多个中间样本、终态和中断点。颜色记录有效颜色／透明度，空间记录主体矩形与视觉层变换；命中与焦点从真实输入路径观测。不同平台的帧率可以不同，对比以时间轴为基准。持续动画额外记录隐藏或离页后是否继续提交帧。

| 实验 | 可判定证据 | 扩展决策 |
| --- | --- | --- |
| 固定宽／自然宽按钮先加载再换词 | 加载前后占位和相邻项边界、spinner 中心、活动内容身份、快速编辑后的终态。 | 如播放轨迹可表达而旧内容保留／自然尺寸测量不可表达，优先补控件呈现部件。证明确有第二消费者后再提取公共部件。 |
| 高亮 A→B→C→B 连续换向 | 记录各次输入时间与 Rect 中心／宽度；比较转向前后相邻帧的速度以及最终对齐。位置连续但速度出现可重复停顿时，复核目标坐标和缓动重启。 | 排除坐标、重测量和重复写入后，若根因确为播放端初速度丢失，才提交 Core 弹簧重定向设计，附同一路径的前后曲线。 |
| Popover 进入中关闭后重开 | 记录锚点、方向、当前位置、活跃请求 ID、最终宿主数量及焦点。 | 坐标错误归定位或宿主；旧回调卸载新层归请求所有权；只有轨迹无法通过现有通道表达时评估动效库扩展。 |

首批产品验收只使用前两项及其减少／关闭、离页场景；弹层专项在对应页面进入实施时执行。执行结果归一份验收记录，专题保留算法和实验设计。[测试与证据](../tests/design.md)
