# 设计语言核心

**工程**　[AtomUI.DesignLanguages.Arc](../../../src/AtomUI.DesignLanguages.Arc/AtomUI.DesignLanguages.Arc.csproj)　·　[子模块索引](../overview.md)

语言包通过 `UseArc()` 注册 `ArcLanguage : DesignLanguage<ArcToken>`，语言 ID 为 `Arc`。核心引用 AtomUI.Core 的公共词汇与生成器。控件类型、AXAML 和桌面宿主分别从下游接入。首版变体为 Default 风格、Default 密度、Desktop 形态，支持 Light 与 Dark。[语言编写指南](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/docs/guides/theming/writing-design-languages.md)

## 求值合同

| 阶段 | 输入与输出 | 设计约束 |
| --- | --- | --- |
| 定义种子 | 外观决定背景、前景和语义状态色的缺省值；强调色种子默认 Neutral；提供基础字号、控件高度、圆角与动效默认值。 | 一个主题在两种外观下共享强调色选择，密度与控件尺寸独立。 |
| 推导 Arc 角色 | 按种子和外观产生强调墨色、弱染色、选择轨道、勾选字形、未选与已选滑块色、品牌渐变端点。 | 预设严格对应上游色表；对于自定义颜色，公开说明派生规则并检验有效填充与字形的对比。 |
| 推导共享 Token | 将表面、文字、边框、尺寸、阴影和时序映射到生效的 Global Token；补齐桌面控件使用的 Map／Alias。 | 派生值读取前一步的有效值。用户对主题或局部作用域的显式写入遵循框架冻结规则。 |
| 控件视图 | 下游规则读取 `context.Language` 和 `target.Global`，写入本控件 Own Token；必要时写当前控件允许覆盖的 Global Map／Alias。 | 用户对其他控件或兄弟作用域的值保持隔离。按控件包覆盖 schema。 |

Foundation 的 OKLCH 色值在编制桌面色表时统一转换为 sRGB，保留 alpha；需要 `color-mix(in oklab,…)` 的固定预设按上游混色空间计算后转换。Light 和 Dark 各有完整表面层次。选择强调色通过 `ColorPrimary` 种子进入求值；中性实底主动作读取 `ColorBgSolid` 一族。Violet 示例应同时得到中性保存按钮、对应外观的选择轨道、可读滑块和聚焦轮廓。[Foundation](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/foundation.css) · [AtomUI Button 取色路径](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls/Buttons/Button.Variants.cs)

`ArcAccents.GetSeed` 返回八个预设的稳定种子。自定义色在浅色保留种子，深色墨色在 Oklab 提高明度。选择控件在相同色相方向上调整明度，并从当前背景上计算可读字形。D65 转换将输出 RGB 通道收敛到 Avalonia 的 sRGB 范围，与透明混合时保留颜色通道和合成后的 alpha。全局槽位通过 `ThemeConfigBuilder.WithToken` 设置，Arc 专有槽位用 `WithLanguageToken`。[Oklab 定义](https://bottosson.github.io/posts/oklab/) · [F02 验收](../../planning/arc-desktop/tasks.md#f02)

## 组织与验证

建议在语言工程内按色板、Token 求值、动效定义分目录。时序参数只在语言层定义一份；字体注册与字体文件交给资源所有者。生成的语言身份、类型化 token schema 与入口由普通应用启动路径验证。[动效实现](../motion/design.md) · [字体与排版](../fonts/design.md)

取值实验用同一种子切换明暗，再在一个子作用域覆盖强调色、在另一个子作用域覆盖已派生的文字色。记录解析后的资源与代表控件实际画刷，同时确认父作用域继续保持原值。无官方对照的桌面角色保留映射依据，来源为框架语义推导。
