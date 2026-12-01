# ArcUI 桌面设计语言完整研发计划

**2026-11-30 · 规划基线 · 待实现**

产品目标是让桌面应用通过公开的 AtomUI 控件和 Arc 主题包获得 Arc 的视觉、输入与动效；让 Gallery 中每个原例都能在普通应用中复现。当前资产为工程骨架、总体与模块设计、一个压缩后的品牌横幅预览。Arc 产品实现、运行验收和发布均待开始。

| 研发入口 | 用途 |
| --- | --- |
| [任务台账](tasks.md) | 66 个工作包。含直接前置、写入／验收职责、可关闭条件、状态和证据登记入口。 |
| [Arc 参考项与原例](arc-coverage.md) | 145 项逐一落实到技术承载、工作包、代表性操作与上游引用。 |
| [AtomUI 终端 Token 归属](atomui-tokens.md) | 119 项逐名分配到 8 个规则工作包，核对两类完整性。 |

## 1. 整版完成条件

1. **产品包可独立消费。** 交付 Arc 语言核心、共用主题、桌面主题、ColorPicker 和 DataGrid 五个 NuGet。普通应用以 `UseArc` 注册，配对启用所需控件包，两类可选包可分别使用。实际候选包的依赖、schema、AXAML 资源及许可完整。
2. **四个主题包覆盖锁定控件契约。** 共用 2、桌面 112、ColorPicker 4、DataGrid 1 个非抽象终端各有唯一生效规则，能读取生效的全局与控件值。实例 Theme、作用域、清除覆盖与 Semantic PART 通过正常入口验证。无同名 Arc 原例的桌面控件也要有角色映射和代表状态。
3. **固定 Arc 基线有逐项交付。** 2 个基础项、121 个 UI 和 22 个 Block 均有归属与验收。可映射的能力落到项目公开主题与控件；复合场景交付可移植组合及使用示例；绘制、编辑和手势类交付可操作的能力。文档说明、静态图和演示页私有补丁不能代替产品契约。已知近似保留差异、影响与决定，未解决的必需行为继续待验收。
4. **动效可验证。** 标准、减少、关闭三种模式的状态语义一致。按压、换词、宽度变化、共享高亮、浮层、持续渲染和手势按各自原例验收。明确业务状态所有者、最新请求接管、取消、脱离与清理。框架扩展基于已复现的具体缺口。
5. **桌面 Gallery 与文档可使用。** 保留原页／变体身份及可直达入口，使用客户端文档、键盘、焦点、窗口、剪贴板和文件选择。相同源码的四个主题切换注册项可共用一个页面与实现，分别验收。示例能在普通应用消费；安装、资源来源和桌面差异可查。
6. **发布分阶段判定。** 候选通过已声明目标的测试、真实包消费和桌面后端验证后，可进入发布就绪评审。对外分发还需实际发布权限，正式交付须从目标渠道回读核验。

范围固定在 [arc-library 8302b52 的注册表](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry.json)、[AtomUI v6.3.1](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/AtomUI.slnx) 与本仓[八个工程](../../../AtomUI.DesignLanguages.Arc.slnx)。架构设计选择 Default 风格、Default 密度、Desktop 形态和 Light／Dark。网页新增项、Pro 专有内容、移动端、浏览器宿主及真实后台服务不计入本版完成分母。原例中的登录、订阅、传输、业务数据以清楚标注的本地适配器重放；真实剪贴板、键盘、窗口及文件选择仍按宿主契约取证。

## 2. 来源、设计需求与验收归属

总体架构及 11 篇子模块均为待评审设计。下表将其中独立要求落到负责验收的任务，原始数值与机制保留在来源文档。构建配置另按实际工程核对，不从 Int 相似功能推断 Arc 已完成。

| 需求 | 主定义与适用范围 | 唯一验收归属及对应结果 |
| --- | --- | --- |
| D01 语言与依赖边界 | [总体架构 §1–3](../../architecture/overview.md)、[语言核心](../../modules/design-language/design.md)、[构建依赖](../../../Directory.Packages.props) | [F02](tasks.md#f02) 语言身份、有效种子和全局推导；[K10](tasks.md#k10) 全包集成。 |
| D02 共用及桌面主题 | [共用层](../../modules/controls-themes/design.md)、[桌面主题及部件](../../modules/desktop-controls-themes/design.md)、[框架覆盖校验](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Generator/DesignLanguages/ControlTokenRuleAnalysis.cs) | 每一终端归 K01–K08 中的一个工作包；[K09](tasks.md#k09) 核验启动闭包。语言级模板通过 [P01](tasks.md#p01) 验收。 |
| D03 独立可选模块 | [ColorPicker](../../modules/colorpicker-themes/design.md)、[DataGrid](../../modules/datagrid-themes/design.md) | [K07](tasks.md#k07)、[K08](tasks.md#k08) 分别负责 schema；[P16](tasks.md#p16)、[P18](tasks.md#p18) 分别负责可操作外观与状态。 |
| D04 运动入口与时序 | [动效 §1–4](../../modules/motion/design.md)、[固定参考曲线](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/motion-tokens.ts) | [M01](tasks.md#m01)、[M02](tasks.md#m02)、[M03](tasks.md#m03)、[M04](tasks.md#m04)、[M05](tasks.md#m05)、[M06](tasks.md#m06) 分别验收预设、按压、测量、高亮、浮层、手势／持续运动。 |
| D05 偏好、生命周期及扩展 | [动效 §5–6](../../modules/motion/design.md)、[主题提交与收束](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/architecture/systems/motion/theme-commit-settle.md) | [M07](tasks.md#m07) 负责能力缺口与复用决定；[Q02](tasks.md#q02) 核对真实轨迹与释放证据。 |
| D06 配套资源 | [字体](../../modules/fonts/design.md)、[图标](../../modules/icons/design.md) | [F03](tasks.md#f03)、[F04](tasks.md#f04) 分别负责字体与图标；候选包内容由 [R01](tasks.md#r01) 验收。 |
| D07 桌面化的原页与组合 | [Gallery 页面](../../modules/gallery/design.md)、[桌面宿主](../../modules/gallery-desktop/design.md)、[Arc 条目清单](arc-coverage.md) | [G01](tasks.md#g01) 负责外壳与宿主入口，每条原例由清单中的任务负责。[G03](tasks.md#g03) 核验最终索引、文档与代码消费。 |
| D08 回归与输入证据 | [测试设计](../../modules/tests/design.md)、[架构 §7](../../architecture/overview.md) | [V01](tasks.md#v01) 负责可重放入口，[G02](tasks.md#g02) 负责纵切，[Q01](tasks.md#q01)、[Q02](tasks.md#q02) 分别验收输入／可读性和动效／资源。 |
| D09 构建与分发 | [目标框架](../../../build/Common.props)、[包元数据](../../../build/PackageMetaInfo.props)、[版本](../../../build/Version.props)、[Gallery 宿主工程](../../../gallery/ThemeArcGallery.Desktop/ThemeArcGallery.Desktop.csproj) | [R01](tasks.md#r01)、[R02](tasks.md#r02)、[R03](tasks.md#r03)、[R04](tasks.md#r04) 分别负责候选包、Gallery 分发、就绪评审和渠道回读。 |
| D10 桌面目标与平台差异 | 总体架构声明 Desktop；正式支持 OS、RID 和发布渠道由 [F01](tasks.md#f01) 登记。 | [Q03](tasks.md#q03)、[Q04](tasks.md#q04)、[Q05](tasks.md#q05) 各对其适用的原生目标负责；[R03](tasks.md#r03) 汇总已声明的范围。 |

[模块索引](../../modules/overview.md)是设计导航，协议与关键值由专题拥有。[Int 的架构](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/docs/architecture/overview.md)用于比对工程组织和独立包消费。Int 的密度、图标集、其他字体及其全平台门槛不自动转为 Arc 的要求。

## 3. 产品交付与工作顺序

### 1.0 实施与交付契约

| 范围 | 实施基线 |
| --- | --- |
| 源码与版本 | 设计稿基线 `48a908887`，任务规划基线 `d243734eb`，Arc 参考 `8302b52ed9dc79ae7ca699b158a98dfdf09656f7`，AtomUI `v6.3.1`，Avalonia `12.2.0`。发布分支为 `release/1.0`，包版本候选沿用 `6.3.1`，由 R03 核验最终版本。 |
| 五个 NuGet 包 | `AtomUI.DesignLanguages.Arc`、`AtomUI.Controls.Themes.Arc`、`AtomUI.Desktop.Controls.Themes.Arc`、`AtomUI.Desktop.Controls.ColorPicker.Themes.Arc`、`AtomUI.Desktop.Controls.DataGrid.Themes.Arc`。发布构建覆盖 net8.0、net10.0、net11.0。ColorPicker 和 DataGrid 两个主题各依赖共同的桌面主题，可独立启用。 |
| Gallery 候选 | `net10.0`，先以 macOS Apple Silicon（`osx-arm64`）作为原生候选验收目标，采用依赖 .NET 10 的桌面发布目录。平台声明由发布负责人确认，见下表。 |
| 预定渠道 | 五包采用 NuGet.org，Gallery 压缩包采用项目 GitHub Releases。R03 核验项目、发布身份、版本和渠道，R04 取得授权后执行。 |
| 许可与可选资源 | Arc 新增代码沿用本仓 Apache-2.0。随包出货的第三方代码、几何或二进制保留各自许可和归属，Arc 参考源码为 MIT。Inter 复用现有 NuGet 及其 OFL-1.1 字体声明。F03 决定 Geist，F04 核对图标，F05 决定复杂能力及新增依赖。R01 从实际候选包核查许可和依赖。 |
| 作用域 | Default 风格、Default 密度、Desktop 形态、Light／Dark 外观。主题配置作用域的种子及显式覆盖独立生效，宿主负责系统减动、原生窗口和平台服务。裁剪、NativeAOT、签名安装器按后续正式发行声明纳入验收。 |

| 待确认的条件 | 责任与影响 |
| --- | --- |
| 平台支持声明 | 发布负责人在 R03 前确认 macOS、Windows、Linux 的正式平台组合。Windows 和 Linux 在目标 RID、窗口后端及验收环境可用时分别执行 Q04、Q05，结果进入 R03。 |
| 第三方资源及复杂能力 | F03、F04、F05 的归属人查明供应版本、许可和分发方式。未确认的资源约束相应还原精度、控件场景及 AOT 兼容声明。 |
| 发布权限 | 发布负责人在 R03 核验渠道与身份，用户授权后启动 R04。 |

### 复杂组件的交付入口

复杂场景以 `gallery/ThemeArcGallery/Examples` 下的可复用源码作为应用入口。每个案例随公开用法列出它需要的 Arc 包、运行时和资产。由相应组件任务在只引用发布包与示例源码的普通 `.NET 10` 窗口中复验。

| 能力 | 选定实现与依赖 | 普通应用验收 |
| --- | --- | --- |
| 图表与绘制（P23、P24） | 基于 Avalonia `Control.Render`、`DrawingContext` 和 AtomUI 提示层。紧凑及基础图表共用数据到坐标的转换。刷选、层级和分布使用可复用绘制及输入部件。应用提供数据、有效主题角色和选择回调。 | 折线、柱、扇区、日历热图、仪表及分布、层级、对照图逐项核对数据映射、指针命中及键盘探查。刷选手柄和主图共享一个区间值。 |
| 富文本（P20） | 以 MIT 的 `AvaloniaRichEditor` 1.3.0 为样例级可选依赖。Arc 包与浮动工具栏组合，使用编辑器公开文档、选区和事务。HTML 经编辑器格式化入口，Markdown 快捷转换、斜线菜单和 Markdown 序列化通过作用于同一文档模型的适配器实现。 | 编辑、格式化、撤销和重做，覆盖中英文 IME。选区锚定工具栏，HTML 与 Markdown 导出后按 Arc 案例涵盖结构回读。P20 验证 Avalonia 12.2.0 的运行兼容后锁定实际依赖。[NuGet 包](https://www.nuget.org/packages/AvaloniaRichEditor/1.3.0) · [上游文档模型](https://github.com/centwon/AvaloniaRichEditor/blob/main/docs/ARCHITECTURE.md) |
| 笔迹（M06、P20） | Avalonia 指针捕获与 `DrawingContext`，封装样本、宽度插值和笔划集合。宿主通过公开方法撤销、清空和串流导出。PNG 走 Avalonia 渲染，SVG 写同一笔划几何。 | 重放两种速度，取消时释放捕获，撤销后 PNG/SVG 都能读取且指向同一组笔划。 |
| 手势与持续绘制（M06、P06、P15、P24–P26） | 复用 AtomUI 按钮、滑块、容器与 Avalonia 的捕获／拖放。组件状态保存目标区间、对象 ID 或捕获指针，图表或指示器按实际可见性提交绘制。文件选择使用宿主 `StorageProvider`。 | 以相同业务数据检验取消、夹取、重排、拖出与脱离。停止提交帧及释放捕获在对应生命周期用例记录。 |

已查阅 AtomUI 6.3.1 的公开控件清单、AtomUI Charts `b53f18bb` 的 preview 版本和商业许可，以及 [LiveCharts2 Avalonia 2.2.0](https://www.nuget.org/packages/LiveChartsCore.SkiaSharpView.Avalonia/2.2.0) 的 Avalonia 11 依赖声明与 [Avalonia 官方富文本编辑器](https://docs.avaloniaui.net/controls/documents/richtexteditor/) 的许可依赖。首版图表的交付路径使用 Avalonia 自绘及现有 AtomUI 部件，富文本依赖限定在样例宿主。实际运行结果由 P20、P23、P24 和 M06 分别登记。

### 里程碑

| 里程碑 | 可供下游使用的产出 | 实际放行条件 |
| --- | --- | --- |
| 基线与可用工具 | [F01](tasks.md#f01)、[F03](tasks.md#f03)、[F04](tasks.md#f04)、[V01](tasks.md#v01) 交付适用范围、字体／图标入口及可重放宿主；[F05](tasks.md#f05) 决定复杂项承载。 | 文档目前可作为输入；启动研发后才能核验运行产物。缺少某个可选字体或外部组件只冻结相关精度或消费路径。 |
| 语言与桌面主题启动 | [M01](tasks.md#m01)、[F02](tasks.md#f02)、[K01](tasks.md#k01)、[K09](tasks.md#k09)；桌面 112 项由 K02–K06 分族提交，再由 K09 合并。 | 真实生成器与启动路径接受语言、共用和桌面 schema，真实控件读取 Arc 资源。先做规则覆盖可避免把生成器的完整性检查误判为单页视觉失败。 |
| 首批纵切 | [G01](tasks.md#g01)、[P01](tasks.md#p01)、[P02](tasks.md#p02)、[G02](tasks.md#g02)；输入来自 M02–M05 的相应机制。 | 普通消费者与 Gallery 同时验证 Button、Button group；自然宽／固定宽、锚点、键盘、快速换向、减动及离页可重放。其余不依赖此结论的来源、资源和可选包工作可继续。 |
| 完整控件与场景 | K07、K08、K10 负责可选包闭包，其余 P 任务负责 UI 和桌面精修，B01–B05 负责 22 个 Block。 | [逐项清单](arc-coverage.md)中每条均有桌面落点和对应操作证据；动态、交互与桌面扩展分别验收。 |
| 候选与平台验收 | [G03](tasks.md#g03)、[Q01](tasks.md#q01)、[Q02](tasks.md#q02)、[R01](tasks.md#r01)、[R02](tasks.md#r02)，以及适用原生目标的 Q03–Q05。 | 验收同一候选来源，五包独立可消费，Gallery 可启动，图标字体离开开发机仍生效。新确认的配套包归入候选清单。 |
| 发布与复取 | [R03](tasks.md#r03)、[R04](tasks.md#r04)。 | 就绪核对通过并获得对应发布授权后才执行 R04；渠道内容可独立下载、解析依赖并复现代表页面。 |

依赖图位于[任务台账](tasks.md)，每个前置都是可消费产出。表中顺序用于安排集成，细分工作按真实依赖启动。例如取色器主题先核验 K07 的四个规则，对应原页的格式形变待 P22 的文字能力；日历与日期选择器共用一份基础，主题切换四变体共享同一实现。Block 的真实源依赖已进入任务图，包括登录依赖 OTP、欢迎页依赖折线与迷你趋势图。

**首轮可启动工作。** [F01](tasks.md#f01) 核对目标与原例决策，[F03](tasks.md#f03) 建字体消费验证，[F04](tasks.md#f04) 核对图标来源，[V01](tasks.md#v01) 准备可重放验证入口。这四项职责独立。其后 M01 提供时间契约，F02 接通语言与资产，K01 再向五组桌面规则提供共用层。没有为尚未验证的图表供应、编辑器、跨平台环境或 Core 扩展估算固定日期。

### 动效还原的关键路径

M01 先区分 CSS 分段曲线与 Motion 弹簧的视觉收敛时间。M02 用现有 InteractionEffect 处理表面按压，M03 把自然宽度和退出内容交给 Arc 语言模板；G02 在普通应用中验证加载时保宽、成功时相邻项让位。M04 在同一按钮组记录 A→B→C→B 的时间和矩形。M07 只有在排除坐标、测量和重复写入后仍能复现速度不连续时，才把问题升级为播放器扩展。复用、近似和真正的框架缺口在相应验收项分开登记。[动效实现设计](../../modules/motion/design.md)

## 4. 任务交接与并行约束

| 写入或资源 | 唯一维护人与顺序 |
| --- | --- |
| `src/AtomUI.DesignLanguages.Arc` | F02 维护注册、语言 Token/schema 和共享词汇。M01 维护曲线表，M02／M05 各写独立效果／槽位；汇总入口交由语言核心负责人整合。 |
| 四个 `.Themes.Arc` 工程 | K01–K08 按[逐名归属](atomui-tokens.md)写规则；K09／K10 接入注册和校验。P 类任务按族接管对应模板与样式，不并行修改同一规则或 AXAML。 |
| 共享模板目标与动效 | M03 维护内容测量／退出层合同，P01 维护 Button 视觉树；M04 维护矩形接管合同，P02 维护组容器与输入。先交接口与样例，再串行接入同一模板。M07 负责跨仓缺口，生效版本由 F02／主题集成负责人更新。 |
| 页面、宿主和资源 | 各 P／B 任务写各自页面与场景。G01 维护窗口、平台服务、公共导航入口；最终路由、索引和本地化整合归 G03。字体、图标和横幅分别由 F03、F04、G01 维护。 |
| 外部能力 | F05 明确图表／编辑器／笔迹等能力能否通过当前依赖消费。原型写在实际场景，正式交付要有公共使用入口或可移植源码、授权资产、输入验证与回退。缺少上游授权或合适发布版本时保留受影响项，不能把缺口推给 Gallery。 |
| 验证、构建与工作区 | V01 维护测试宿主及数据驱动；每族提供最小回归，Q01／Q02 汇总稳定源码后的受影响场景。构建配置、包版本和生成输出由集成／发布负责人串行操作，复用相同输入产物。原生弹窗、剪贴板、指针与焦点录制独占当前桌面会话。 |

首次包发布沿用现有工程的版本与 TFM 约定；拟发布版本在 F01／R03 核定。系统减少动效偏好由宿主适配，标准／减少／关闭的应用内行为仍需完成。正式支持平台由 F01 固定；候选验证行可按正式范围标注不适用并给出依据，未确定或缺设备不能冒充通过。NativeAOT、某一窗口后端和桌面安装器只在对应发行声明适用时进入验收。可回放输入和共享运行结果只存一份；不同平台记录真正存在的差异。

## 5. 当前结论

本计划已把锁定范围拆为有依赖和验收归属的工作包，并为每个上游注册项、每个终端 Token 建立唯一索引。当前完成的是规划覆盖。运行就绪与正式交付两项结论均尚无实施证据。工作目录和分支沿用当前环境；开始规划不含代码实施、派发、创建分支／worktree、提交、推送或对外发布。
