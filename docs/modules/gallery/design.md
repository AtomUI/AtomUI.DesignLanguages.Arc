# Gallery 页面与 Showcase

**工程**　[ThemeArcGallery](../../../gallery/ThemeArcGallery/ThemeArcGallery.csproj)　·　[子模块索引](../overview.md)

路由按 Arc 原始页面身份组织。搜索同时索引 Arc 名称、中文用途和实际 AtomUI 控件。例如搜索 Button 可发现基础按钮、复制按钮和操作组；三个页面各自保留原例与用户动作。可借用 Int Gallery 的 GalleryBase 外壳、ShowCaseItem 和分作用域预览。GalleryBase 为拟复用依赖，当前骨架列出的项目引用是实际依赖基线。[Int Gallery 组织](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/docs/modules/gallery-and-tests/design.md)

### 页面的最小组成

每个页面声明原页、固定参考文件、桌面用途、展示顺序和可重放初态。预览默认可直接操作；展开后展示使用公开控件的 AXAML，异步命令附必要的 C#。技术差异紧贴相关示例，例如“加载保宽已验证，宽度弹簧待对照”。无适合的 AtomUI 控件时，标注组合中各控件的职责。多个独立实例只用于静态明暗对照；剪贴板、焦点或异步文件选择均在单一活动实例中演示。

| 首批页 | 保留的原始意图 | 桌面交互 |
| --- | --- | --- |
| Button | 样式、图标与尺寸、反馈与状态、保存后换词 | 编辑文档标题，键盘保存并重新编辑；复制链接走剪贴板；附件示例从文件选择器取得选择结果，之后以本地模拟任务显示忙碌／失败／完成。取消文件选择回到之前的稳定状态。 |
| Button group | 整行 `ShowCaseItem` 内的三组居中操作。文档行提供 Share、Duplicate、Archive 和更多操作，缩放行显示可滚动更新的百分比，编辑行使用实色 Save、Preview。 | 验证确认换词、缩放、编辑模式、窄宽折叠、方向键和菜单焦点返回。源码从标准卡片入口打开。 |

[Arc Button 页](https://uiarc.dev/components/button) · [Arc Button group 页](https://uiarc.dev/components/button-group)

页面数据与命令由示例实例持有。离页时取消自身拥有的模拟请求，释放系统服务回调；返回时从明示初态重放。复制结果根据剪贴板回执更新，附件示例只需要选择结果与模拟任务。主题负责图形、颜色、模板和轨迹。采用普通应用也能复用的组合前，演示专用原型与产品主题能力应清晰标明。[宿主与系统服务](../gallery-desktop/design.md)

### 后续扩展

使用同一页面约定承载 Action button、Copy button、Split button、三种操作组和形变按钮等原页。一个原页可以引用多个 AtomUI 控件；同一段组合可在多个页面中复用。优先选择一个能显露新契约的页面，例如 Command palette 用分组结果、焦点和连续移动的高亮验证组合能力。完整的覆盖与优先级由[总体架构](../../architecture/overview.md)限定。
