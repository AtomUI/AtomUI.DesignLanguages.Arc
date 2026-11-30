# AtomUI.DesignLanguages.Arc

AtomUI 桌面端的 Arc 设计语言工程骨架。工程组织参考 AtomUI.DesignLanguages.Int，视觉与交互设计以 [arc-library](https://github.com/kuratlielia/arc-library/tree/8302b52ed9dc79ae7ca699b158a98dfdf09656f7) 为基准。

| 目录 | 工程职责 |
| --- | --- |
| `src/` | Arc 设计语言、共用控件、桌面控件、ColorPicker 和 DataGrid 五个包 |
| `gallery/` | Gallery 共用工程和桌面宿主工程 |
| `tests/` | Gallery 与主题契约测试工程 |
| `build/` | 共享构建属性、版本和输出路径 |

工程处于骨架阶段，以下设计文档供实现前评审。

## 设计文档

- [总体架构](docs/architecture/overview.md) 定义语言包、控件主题、Gallery 的边界和首批验收范围。
- [子模块设计索引](docs/modules/overview.md) 对应八个工程，并收录字体、图标与动效专题。
- [动效实现设计](docs/modules/motion/design.md) 说明按压、内容换词、按钮组高亮和弹层的执行路径与框架扩展条件。

## 研发计划

[完整研发计划](docs/planning/arc-desktop/plan.md) 汇总任务依赖、首批纵切、全量覆盖和发布验收。[任务台账](docs/planning/arc-desktop/tasks.md) 是后续按任务编号执行和登记证据的入口。
