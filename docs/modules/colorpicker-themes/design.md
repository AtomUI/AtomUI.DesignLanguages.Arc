# ColorPicker 主题

**工程**　[AtomUI.Desktop.Controls.ColorPicker.Themes.Arc](../../../src/AtomUI.Desktop.Controls.ColorPicker.Themes.Arc/AtomUI.Desktop.Controls.ColorPicker.Themes.Arc.csproj)　·　[子模块索引](../overview.md)

此包连接 AtomUI 取色器包与桌面 Arc 主题。公开接入配对使用 `UseDesktopColorPicker()` 与 `AddDesktopColorPicker()`。单色触发器、单色面板、渐变触发器和渐变面板分别覆盖其终端 Token。Arc 原页对照单色取色；渐变编辑器按 AtomUI 的桌面扩展处理，共用棋盘格、面板和对比度角色。[Arc 取色器](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/color-picker/color-picker.tsx) · [AtomUI 单色取色器](https://github.com/AtomUI/AtomUI/blob/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls.ColorPicker/ColorPicker.cs) · [K07 验收](../../planning/arc-desktop/tasks.md#k07)

| 部位 | 固定基线与实现决策 |
| --- | --- |
| 触发器 | 44 DIP 高，圆角 22，32 DIP 色块，10 DIP 间距；参考 padding 为上下 6、左 6、右 16。先检查触发器 padding、文本边距与边框叠加后的实际几何。 |
| 棋盘格与色面 | 10 DIP 棋盘重复周期；透明度变化时保留底图可见。浅色使用 surface，深色浮层使用 raised surface。颜色本体、alpha、棋盘及边框各自取值。 |
| 编辑面板 | 参考宽度上限 19 rem，饱和度／亮度区域高 164 DIP、圆角 16。桌面容器按实际工作区与弹出方向约束，滑块和输入的命中区域独立于装饰和阴影。 |
| 开闭 | 原实现从触发器区域揭示面板，并让阴影跟随揭示形状。先以同一视觉根内覆盖弹层验证裁切和尺寸；原生 Popup 路径另核对触发器与窗口坐标。常规弹层淡入可作为阶段结果，揭示轨迹须单独取证。 |

[取色器样式](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/color-picker/color-picker.module.css) · [动效的定位与生命周期](../motion/design.md)

命中饱和度区域并拖动时，输入归现有取色器；装饰裁切层不接管指针。区分通知 `ValueChanged`、确认操作及 `ValueSelected`。保留即时同步、完成时同步和需确认模式各自的公开含义，显示草稿时避免写回上次提交值。主题变更只更新表面与文本等设计值，不应产生新的业务颜色提交。

验收选一款半透明颜色，在浅深色下显示棋盘，打开、拖动并对照即时读数，然后分别确认与取消。记录打开位置、确认前后 Value、事件次数和焦点返回。窗口空间不足或触发器靠近边缘时，记录实际翻转与面板可见边界；该场景在取色器模块开发时执行。
