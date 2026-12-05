# ButtonGroup Changelog

记录 ButtonGroup 的控件级设计、API、主题契约、Token 和实现结构变化。发布说明由仓库根级变更日志维护。

## 2026-12-04

- Docs
  - 建立 Arc PC ButtonGroup 的架构设计、实现原理、Semantic Part 与 Token 文档。
- Implementation
  - 在共用控件工程实现操作契约与折叠判定，在桌面终端实现接合布局、命令导航、标签过渡和菜单会话。
  - 将 Gallery 的文档操作、缩放和实色编辑示例接入正式控件，增加视口往返、输入路由、焦点恢复和生成部件样式回归。
- API
  - 定义共享操作项、标签预留、折叠与数据驱动的 `MoreActions` 契约，桌面终端负责输入与菜单会话。
- Theme
  - 定义组与子项类型键主题、有效模板部件和生成 Style 的定制范围。
- Token
  - 定义桌面段尺寸、接缝、高亮及内容动效的终端 Own Token 语义。
