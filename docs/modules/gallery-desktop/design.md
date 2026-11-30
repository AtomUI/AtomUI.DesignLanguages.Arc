# Gallery 桌面宿主

**工程**　[ThemeArcGallery.Desktop](../../../gallery/ThemeArcGallery.Desktop/ThemeArcGallery.Desktop.csproj)　·　[子模块索引](../overview.md)

桌面宿主是 Gallery 的组合入口。当前工程目标 net10.0，引用 Avalonia.Desktop、AtomUI.Generator 和 Gallery 共用工程。它选择平台后端、注册字体和控件／主题包、建立窗口并向示例提供平台服务。主题规则和页面内容留给各自模块。[Int 的宿主入口](https://github.com/AtomUI/AtomUI.DesignLanguages.Int/blob/e98a7d060b4a40d0a175cf284d3416f3b4be0b19/gallery/ThemeIntGallery.Desktop/Program.cs)

| 启动阶段 | 设计约定 |
| --- | --- |
| 平台与字体 | 建立桌面 AppBuilder，接入 Avalonia／AtomUI 的平台选项，在首次测量前注册嵌入 Inter。可选 Geist 与系统回退由[字体文档](../fonts/design.md)定义。 |
| AtomUI 服务与语言 | 通过公开配置入口启用桌面控件；对确需使用的可选包成对启用控件和 Arc 取值；选择 Arc 为初始设计语言。生成器参与应用启动注册。 |
| 窗口与作用域 | 主窗口承载导航、工作区、原页链接与明暗／动效设置。局部预览使用主题作用域；系统级变化和窗口销毁由宿主管理。 |
| 原生交互 | 由当前 TopLevel 的剪贴板、文件选择和窗口所有权承载实际操作。宿主将成功、取消、失败传回示例；用户取消选择时不创建上传模拟任务。 |

减少动效的系统偏好是平台适配输入；识别能力和优先级验证前，先由用户在 Gallery 显式设置标准／减少／关闭。切换全局主题使用 AtomUI 的提交机制。原生 Popup 和窗内叠加层拥有不同坐标系与生命周期，锚点场景在相应后端采样并记录。

启动冒烟检查使用实际桌面入口打开首批页面，验证字体集合、主题身份、窗口所有权和关闭后的资源释放。Headless 复用相同的主题注册配置，以测试替身替代文件选择与剪贴板。结果归入[测试设计](../tests/design.md)。
