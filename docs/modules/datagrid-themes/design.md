# DataGrid 主题

**工程**　[AtomUI.Desktop.Controls.DataGrid.Themes.Arc](../../../src/AtomUI.Desktop.Controls.DataGrid.Themes.Arc/AtomUI.Desktop.Controls.DataGrid.Themes.Arc.csproj)　·　[子模块索引](../overview.md)

本包以 Arc 的 sortable-data-table 为视觉依据，目标控件为 AtomUI 桌面 DataGrid。接入配对使用 `UseDesktopDataGrid()` 与 `AddDesktopDataGrid()`。规则将表格角色映射到 `DataGridToken`，例如 HeaderBg、HeaderColor、CellPadding、RowHoverBg、选中行前景／背景与分隔线。数据、排序命令、列模型、选择与虚拟化归 DataGrid。[Arc 表格样式](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/sortable-data-table/sortable-data-table.module.css) · [AtomUI 表格词汇](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.DataGrid/DataGridToken.cs) · [K08 验收](../../planning/arc-desktop/tasks.md#k08)

| 视图 | 映射与验证 |
| --- | --- |
| 表头和正文 | 参考表头高 44 DIP、普通行高 52 DIP，水平 padding 16 DIP，文本 14 DIP。以真实行高和边框测量确认，用户显式 RowHeight、换行内容和自定义单元格按应用设置布局。 |
| 排序 | 列头箭头与排序列的背景带表达同一个排序状态。改变排序先提交数据模型，视觉跟随当前列标识；列次序变化、横向滚动及冻结区必须使用可见列的实际几何。 |
| 选择与悬停 | 选中行以强调色弱染到底色上，悬停在有效状态上叠加。显式背景和文字优先；检验选中＋悬停时的文字对比，并保持图标、复选框与键盘焦点可见。 |
| 宽度与滚动 | 桌面版在窄窗口优先保留表格列、排序入口、可见滚动条与横向滚动。Arc 网页在窄屏使用卡片式排列，若需要相同视图可作为独立组合示例。 |

排序位移涉及行容器回收。以稳定行键关联排序前后的位置，仅考虑两次布局中均已实现的可见行；脱离或重新绑定即终止该容器上的装饰请求。如果只能准确复现排序和静态高亮，单独标明行重排动画覆盖程度。面向大量数据时不为整份数据源建立逐行播放会话。[排序与布局参考](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/sortable-data-table/sortable-data-table.tsx)

模块验收使用含重复显示值、稳定主键和足以滚动的数据。依次选择一行、切换排序、滚动到该行离屏、返回，并横向滚动。核对排序键、方向、选择身份、表头对齐与回收行的实际背景。固定行高的样例用于几何对照，自动高度的样例用于验证用户模板仍可正常工作。
