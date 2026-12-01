# 字体资源与桌面排版

**现有依赖**　[Gallery 工程](../../../gallery/ThemeArcGallery/ThemeArcGallery.csproj)　·　[子模块索引](../overview.md)

Arc 的 Foundation 将正文指定为 Inter Variable、展示文字指定为 Geist Variable；代码示例使用平台等宽栈。当前解决方案已引用 `AtomUI.Fonts.Inter` 6.3.1，尚未引入 Geist 字体二进制。字体选择属于语言语义，安装字体、注册集合和决定分发资产属于宿主或独立字体包。[Foundation](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/foundation.css) · [Arc 代码排版](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/code-block/code-block.module.css)

| 角色 | 首版消费策略 | 还原边界 |
| --- | --- | --- |
| 正文、按钮、输入和菜单 | 复用 `AtomUI.Fonts.Inter`，集合 URI 为 `fonts:AtomUIInter#Inter`。已有包使用 Inter v4.1 的 400、500、600、700 四个静态字面，字体随附 OFL-1.1 声明。 | Arc 网页使用可变字体；首批按钮使用 500 字重，可直接选对应字面。其他字重或可变轴差异在相应展示案例评估。 |
| 展示标题 | 首版使用系统已安装的 Geist 或 Geist Variable，缺失时回退到正文。标题使用 `ArcTypography.Display`。 | 首版以系统字体方式提供 Geist。未安装时，展示标题的字面与字宽可能不同于 Arc 网页。 |
| 示例代码、JSON | 使用系统等宽字体，如 macOS 的 Menlo、Windows 的 Consolas、Linux 的 Liberation Mono，再走 monospace 回退。 | 数字等宽需求优先启用数字字形特性，代码字体选择不改变普通按钮文字度量。 |
| 简体中文及混排 | 在拉丁字体后配置可用系统 CJK 字体，如 PingFang SC、Microsoft YaHei UI、Noto Sans CJK SC，并保留系统最终回退。 | 中英文字形来自不同字面的情况要实测基线、行高、截断和可读性。 |

[Inter 字体清单与摘要](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/src/AtomUI.Fonts.Inter/font-manifest.json) · [Geist 官方资产与许可](https://github.com/vercel/geist-font)

### 注册与回退

桌面宿主可用 `WithAtomUIInterFont()` 在 Avalonia 配置阶段登记集合，也可在 AtomUI 配置中使用 `UseAtomUIInterFont()`。注册器以实际 FontManager 及集合 URI 去重。语言核心通过 `ArcTypography.Body`、`Display` 和 `Code` 提供字体栈，实际字面由当前宿主解析。普通应用自行配置 FontFamily 时保留该覆盖。[Inter 注册器](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/src/AtomUI.Fonts.Inter/InterFontRegistration.cs) · [桌面启动](../gallery-desktop/design.md) · [F03 验收](../../planning/arc-desktop/tasks.md#f03accept--字体角色与回退)

正文参考行高 1.4、字距 −0.01 em；展示参考行高 1.1、字距 −0.03 em。换算 DIP 时以该段有效字号为基准，正文 14 DIP 对应字距 −0.14 DIP。只对上游实际使用相应角色的文字生效。标签自然宽度取实际字形测量；字体切换、DPI 变化或回退字面可用后，直接重新布局。[Button 宽度处理](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/button/button.tsx)

### Geist 纳入配套包的条件

正式分发 Geist 时优先复用已有适配包；需要新包时采用独立字体集合与稳定 URI，只在实际工程建立后登记包名。清单记录上游版本、文件名、family、weight、style、文件摘要与随包许可。以干净字体环境证明嵌入字面能加载，避免本机预装字体掩盖漏包。中文预览使用“保存草稿／已保存”，英文预览使用不同宽度的两个动作标签，核对中英混排与邻项布局；缺少 Geist 的结果要注明所用回退字面。
