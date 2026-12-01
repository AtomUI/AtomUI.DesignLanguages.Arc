# Arc ActionButton

ActionButton 用于保存、发布等单次异步操作。按钮内依次呈现待机标签和箭头、执行标签和转圈图标、成功标签和逐步显现的勾选。箭头和勾选使用 `AtomUI.Icons.AntDesign` 的 `ArrowRightOutlined` 和 `CheckOutlined`。失败回到待机并发出 `ActionFailed`，应用可显示错误并允许重试。[Arc 页面](https://uiarc.dev/components/action-button) · [固定源码](https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/components/action-button/action-button.tsx)

## 工程分层

| 工程 | 职责 |
| --- | --- |
| `AtomUI.Controls.Arc` | `AbstractActionButton` 拥有操作、取消、状态、标签和可访问状态。抽象 `AbstractActionButtonToken` 定义跨端共享的排版、图标和动效词汇。 |
| `AtomUI.Desktop.Controls.Arc` | `ActionButton`、终端 `ActionButtonToken`、默认 AXAML 模板和桌面输入反馈。应用通过 `UseDesktopArcControls()` 注册。 |
| `AtomUI.DesignLanguages.Arc` | 保存跨端共享的 Arc 动效时序与曲线。 |
| `AtomUI.Desktop.Controls.Themes.Arc` | 通过 `AddDesktopControls()` 注册桌面 `ActionButtonToken` 的 Arc 取值，并提供多语言应用所需的通用取值。 |
| 后续手机端 | 手机的具体类型继承 `AbstractActionButton`，终端 Token 继承 `AbstractActionButtonToken`。手机模板负责触控尺寸及反馈，由对应的手机主题值包提供 Arc 取值。 |

## 应用接入

```csharp
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;

// Inside the app's UseAtomUI callback.
builder.UseDesktopArcControls();
builder.UseArc(language => language.AddDesktopControls());
builder.WithInitialDesignLanguage<ArcLanguage>();
```

```xml
<atom:ActionButton xmlns:atom="https://atomui.net"
                   x:Name="SaveButton"
                   Label="Save preferences"
                   PendingLabel="Saving"
                   SuccessLabel="Saved" />
```

```csharp
SaveButton.Action = SavePreferencesAsync;
SaveButton.ActionFailed += (_, error) => ReportSaveError(error);
```

`Action` 接收 `CancellationToken`。控件脱离视觉树时取消当前操作并回到待机，旧操作的完成结果不改变当前状态。执行中保留键盘焦点并忽略重复激活。成功默认在 2400 ms 后复位，设置 `ResetAfterMs="0"` 可保持成功状态至下次操作。

标准动效按标签自然宽度调整按钮，图标槽固定尺寸，转圈保持角速度直至淡出。Gallery 让宽度变化围绕预览按钮的中心展开。减少动效保留短淡入淡出，省略缩放、位移、勾选揭示和转圈。通过 `IsMotionEnabled` 或 AtomUI 的 Motion 开关关闭动效时，各阶段直接呈现最终可读状态。

## 桌面验收

对照录屏中的点击、保存、成功与自动复位，使用 Gallery 原路径重放。Headless／Skia 的 1300 × 900 DIP 场景中，按钮中心在完整往返中的横向漂移由 38 DIP 降至 0 DIP。2× 实帧确认箭头与转圈交接、成功勾选逐步显现，以及 `Saving` 只出现在按钮内。终态和交互由 `ArcActionButtonShowcaseTests` 覆盖，原生平台帧时间留待实机采集。
