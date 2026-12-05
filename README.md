# AtomUI.DesignLanguages.Arc

Arc 是面向 AtomUI 桌面应用的设计语言，基于 AtomUI 6.3.2 和 Avalonia 12.2.0。Arc Gallery 提供 145 个原例入口、AtomUI 桌面控件示例以及可复制的 AXAML 或 C#。

## 在 .NET 10 桌面应用中使用

以当前源码构建的 Arc 6.3.1 候选包为例，将候选 NuGet 包所在目录加入项目的 NuGet 源。标准桌面应用引用 `AtomUI.Desktop.Controls.Themes.Arc`，它会带入 `AtomUI.Controls.Themes.Arc` 和 `AtomUI.DesignLanguages.Arc`。ColorPicker 和 DataGrid 各自提供可独立引用的主题包 `AtomUI.Desktop.Controls.ColorPicker.Themes.Arc` 与 `AtomUI.Desktop.Controls.DataGrid.Themes.Arc`。

```xml
<PackageReference Include="Avalonia.Desktop" Version="12.2.0" />
<PackageReference Include="AtomUI.Fonts.Inter" Version="6.3.2" />
<PackageReference Include="AtomUI.Desktop.Controls.Themes.Arc" Version="6.3.1" />
```

```csharp
using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Fonts.Inter;
using Avalonia;

AppBuilder.Configure<App>()
          .UsePlatformDetect()
          .WithAtomUIDefaultOptions()
          .WithFontInter()
          .UseAtomUI(builder =>
          {
              builder.UseDesktopControls();
              builder.UseArc();
              builder.WithInitialDesignLanguage<ArcLanguage>();
          })
          .StartWithClassicDesktopLifetime(args);
```

在使用 `xmlns:atom="https://atomui.net"` 的 AXAML 中添加普通 AtomUI 控件，主题通过应用的语言配置生效。

```xml
<atom:Button Content="Save draft" Color="Default" Variant="Solid" />
```

使用 Arc 的异步操作按钮时，在应用构建器中调用 `UseDesktopArcControls()`，并使用 `UseArc(language => language.AddDesktopControls())` 注册 Arc 的桌面取值。AXAML 使用 `<atom:ActionButton x:Name="SaveButton" Label="Save preferences" />`，C# 将异步方法赋给 `SaveButton.Action`。[ActionButton 设计与用法](docs/modules/arc-controls/design.md)

启用可选模块时，同时注册框架控件和 Arc 主题。使用任一模块时保留该模块对应的两项注册。

```csharp
builder.UseDesktopControls();
builder.UseDesktopColorPicker();
builder.UseDesktopDataGrid();
builder.UseArc(language => language.AddDesktopColorPicker().AddDesktopDataGrid());
builder.WithInitialDesignLanguage<ArcLanguage>();
```

复用图表、文字动效、文档编辑和手势等示例可从 [Gallery 示例源码](gallery/ThemeArcGallery/Examples) 开始。这些示例使用 Avalonia 和 AtomUI 的公开 API，其示例入口在 Gallery 的代码区可见。

## 浏览 Gallery

从仓库根目录运行下面的命令。左侧导航和主窗体菜单复用 AtomUI Gallery 的公共外壳。**Overview** 提供按依赖选择生成的安装命令和快速开始代码。在 **Keep learning** 区域使用 **Search Gallery** 按原例名、路径、AtomUI 控件类型或角色查找。纯 AtomUI 桌面示例分为布局、选择、反馈和内容四组，位于 **Components → Other**。组件页面提供可交互预览和可复制的 AXAML／C# 示例。

```bash
dotnet run --project gallery/ThemeArcGallery.Desktop
```

- 按 Tab 或 Shift+Tab 切换焦点，按 Enter 或 Space 激活控件。在搜索窗口里用上下方向键选择结果，Enter 打开。Esc 清空查询，再按一次关闭。
- 用窗口菜单切换外观、强调色或显示语言。公共外壳提供 English、简体中文、繁體中文和 Português (Brasil)，具体演示数据保留示例用语。
- 用 **Arc design tokens** 查看当前解析后的主题色。用 **Arc motion tokens** 对照 Standard、Reduced 和 Off。系统屏幕取色依赖 macOS AppKit，当前桌面候选采用 macOS Apple Silicon 与 .NET 10。
- Arc 参考包含浏览器动效、输入和 Web 资源。桌面实现的差异及证据按原例登记。[参考项与验收清单](docs/planning/arc-desktop/arc-coverage.md) · [研发与验收记录](docs/planning/arc-desktop/tasks.md)

## 工程与设计

可打包工程位于 `src/`，Gallery 与桌面宿主位于 `gallery/`，契约和交互测试位于 `tests/`。`AtomUI.Controls.Arc` 承载 Arc 专有控件的跨平台基类和共用 Token 契约，`AtomUI.Desktop.Controls.Arc` 提供桌面实现及默认模板。Arc 的控件取值由 `.Themes.Arc` 工程提供。

参考版本、工程分层和交付范围见对应文档。[固定 Arc 参考](https://github.com/kuratlielia/arc-library/tree/8302b52ed9dc79ae7ca699b158a98dfdf09656f7) · [总体架构](docs/architecture/overview.md) · [模块设计](docs/modules/overview.md) · [研发计划](docs/planning/arc-desktop/plan.md)

控件新增、修复与验收遵循 [控件研发规范](docs/engineering/control-development.md)。
