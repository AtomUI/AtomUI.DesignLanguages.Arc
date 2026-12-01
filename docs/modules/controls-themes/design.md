# 共用控件主题

**工程**　[AtomUI.Controls.Themes.Arc](../../../src/AtomUI.Controls.Themes.Arc/AtomUI.Controls.Themes.Arc.csproj)　·　[子模块索引](../overview.md)

本包连接 `AtomUI.Controls` 的公开 Token 与 Arc 语言。`AddCommonControls()` 注册 Avatar 和 Icon 的生成规则，供桌面主题传递启用。具体 Token 的规则按控件族组织，共用的 Skeleton 几何与周期通过 `ArcSkeletonTokens.Apply` 提供。[K01 验收](../../planning/arc-desktop/tasks.md#k01) · [Int 共用包](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/src/AtomUI.Controls.Themes.Int/AtomUI.Controls.Themes.Int.csproj)

| 控件族 | Arc 映射 | 控件与主题的分工 |
| --- | --- | --- |
| Avatar | 小、中、大为 28、36、48 DIP；上游 XL 为 88 DIP，可用显式尺寸展示。回退文字使用前景色，背景使用 muted surface；边框和在线标记使用独立角色。 | Avatar 决定图片、文字、失败回退与可访问名称。规则提供尺寸和颜色；可选状态标记属于组合例子。仅在加载中的新图像出现时对照淡入，缓存命中的图片直接呈现。 |
| Icon | 使用当前控件的有效前景和轮廓语义，复核线帽、连接和显式画刷。 | Icon 及 IconPresenter 管理内容呈现；具体路径及其来源归[图标资产](../icons/design.md)。 |
| Skeleton | 以实际内容列宽约束占位。上游首行高 16 DIP、普通行高 12 DIP，依次错开 90 ms，脉冲周期 1.8 秒，运行 11 次。 | 公共层提供可表达的尺寸及周期值；节拍、次数和停止后静态姿态需与桌面终端及其渲染实现分别核对。 |

[Avatar 样式](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/avatar/avatar.module.css) · [Skeleton 样式](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/skeleton/skeleton.module.css) · [AtomUI 的 Skeleton 词汇](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Controls/Skeleton/AbstractSkeletonToken.cs)

验证通过正常包入口构造真实 Avatar 和 Icon，先确认浅深色与显式尺寸，再换图和切换主题。Skeleton 验证空闲、减少动效、从视觉树脱离时的帧工作。样式声明、动态资源解析、终态截图各回答不同问题。
