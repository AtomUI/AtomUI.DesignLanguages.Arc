# 控件研发规范

本规范适用于本仓库的控件及其基类、控件级辅助呈现、默认模板、设计语言覆盖、Token 取值、Semantic PART 和 Gallery 控件示例。控件的功能与公共契约由控件包持有，Arc 的取值与语言模板由对应的主题包提供。

## 必经验收

**新增或修复控件，在验收前必须使用 `atomui-control-development-guidelines` Skill 检查，并通过该 Skill 的全部适用检查。未执行检查、自动检查失败、已确认的强约束违规尚未修复，或缺少适用的人工复核与运行证据，均判定为验收不通过。** 同一规则适用于控件重构与主题修复。

1. 修改前确认受影响的控件、相关分片、主题包、支持的语言和实际装载组合，记录检查基线。修复功能问题时从正常入口重放原场景。
2. 修改后使用同一 Skill、检查范围和装载参数复检。对自动检查的待核查事项给出源码或运行证据，对建议记录处理结论。将复检结果和构建、测试证据汇入同一份验收记录。
3. 同时验证适用的运行契约。涉及语言主题或 Token 时，核对实际装载、规则覆盖和显式覆盖；涉及公开 Semantic PART 时，在正常消费入口用生成的专用 Style 验证目标、Setter 类型与作用域。影响视觉或交互时验证实际渲染、输入与资源释放。发布目标及 AOT 的验证范围按项目实际声明执行。

## 检查入口

Arc 控件包的默认模板和语言覆盖模板使用自动发现。完整项目检查覆盖 `src/` 下的全部库工程和两个 Gallery 工程。执行示例在仓库根目录运行，`ATOMUI_CONTROL_GUIDELINES_DIR` 指向当前安装的 Skill 目录。检查器需要 Python 3.10 或更新版本，并使用 Skill 随附的依赖清单。

```bash
python3 -m pip install -r "$ATOMUI_CONTROL_GUIDELINES_DIR/scripts/requirements.txt"
python3 "$ATOMUI_CONTROL_GUIDELINES_DIR/scripts/check-control-project.py" \
  --path src \
  --path gallery/ThemeArcGallery \
  --path gallery/ThemeArcGallery.Desktop \
  --theme-loading auto
```

增量检查可用重复的 `--path` 指定受影响的控件工程、主题工程及调用方。自动检查退出码为 0 后仍须完成适用的人工核查和运行验收。C# 和 AXAML 的编译清单以 MSBuild 为准，生成文件随构建产生。

## 本项目约定

- 控件主声明先呈现公开及受保护契约，内部模板属性分别归区。注册字段和包装属性按访问级别与声明顺序组织，DirectProperty 的 backing field 紧邻其包装属性。移动静态成员前核对初始化依赖。
- 控件包声明 Own Token 并提供默认模板。所有 `IControlTokenRule` 实现（含用 `LanguageDesignToken` 的通用取值和跨语言回退取值）都由相应语言取值包提供，也可通过已登记的基语言继承。取值包依赖控件包和相应语言。违反此约束按 `TOKEN003` 判定验收不通过。
- `UseDesktopArcControls()` 启用控件和默认模板。Arc 取值由 `AtomUI.Desktop.Controls.Themes.Arc` 通过 `AddDesktopControls()` 登记。增改终端 Token 时，核对产品支持的语言对该 Token 的规则覆盖与 Schema 摘要，并复验实际模板读取和显式覆盖。
- 自有默认主题和语言覆盖使用与 TargetType 一致的原生类型键。默认样式通过本主题的选择器访问其拥有的模板节点。应用侧公开部件定制使用生成的 Semantic PART Style，并通过正常入口验证实际命中。
- 新增或改造 Gallery 示例使用 GalleryBase 的 `ShowCasePanel` 和 `ShowCaseItem`。整行示例设置 `IsOccupyEntireRow="True"`，使用标准卡片、标题、放大入口和源码抽屉。

## 2026-12-05 取值包范围验收

- 以相同参数 `--theme-loading auto` 检查 `src/` 与两个 Gallery 工程。移除未纳入产品范围的取值包后，覆盖 9 个工程、318 个 C# 文件和 19 个 AXAML 文件，错误、警告和待核查发现均为 0。桌面控件包的取值规则归属符合 `TOKEN003`。
- Release 构建通过，库工程覆盖 `net8.0`、`net10.0` 和 `net11.0`。macOS 桌面 Gallery 通过生产入口创建 1300 × 900 原生窗口，运行依赖中保留 `AtomUI.Icons.AntDesign`。框架图标与 Segmented 的 AntDesign 测试使用独立宿主。该宿主为测试程序集提供已加载的框架翻译目录和对应语言的取值。[框架测试宿主](../../tests/ThemeArcGallery.Tests/AvaloniaTestApp.cs)
- 96 项相关测试全部通过，覆盖 Gallery 启动和导航、Arc 控件示例、AntDesign 浅色和深色图标绘制、Segmented 的 Arc 与 AntDesign 切换。六个 Arc 专有控件的回归测试验证了 Gallery 注册的语言、Arc 浅色和深色下的默认模板与尺寸，以及 CopyButton 显式 Token 和 Semantic PART 样式的作用域。[Arc 控件取值测试](../../tests/ThemeArcGallery.Tests/ArcControlLanguagePackageTests.cs)
