# 上游审计报告：多设计语言 `ControlTheme` 注册重构（AtomUI `6.3.2` 发版前审查）

- **审查对象**：上游 `AtomUIV6` 仓库（分支 `release/6.0`，核心提交 `dde2bd53eaa0f75b9f8f72b85b6bdfb679ed99d9`：`feat(Themes): register scoped design language overrides`，涉及 41 个文件）
- **对照基线**：
  - 方案 A 需求文档：`docs/planning/upstream-language-control-theme-registration.md`
  - 上游架构契约：`AtomUIV6/docs/architecture/foundations/control-registration-contracts.md`（§3.4、§3.5、§6、§8）与 `AtomUIV6/docs/architecture/systems/theming/design-languages.md`（§7）
- **审查日期**：2026-12-02
- **问题归属**：本文第 2 节列出的全部问题与缺口**均属于上游 `AtomUIV6`（`AtomUI.Generator` / `AtomUI.Core` / 上游测试）**，与下游 `AtomUI.DesignLanguages.Arc` 无关。

---

## 一、总体结论与已满足项核验

### 1.1 总体结论

1. **方案 A 核心架构已完整落地，且整体实现质量高**：上游采用程序集级强类型特性 `[assembly: DesignLanguageThemePackage(typeof(TLanguage))]` 声明语言归属，AXAML 回归原生 `x:Key="{x:Type ...}"`，编译期模型、启动清单 v4、双层指纹、Semantic PART 校验、运行时双层资源提供者与 `ThemeManager` 作用域解析已形成完整闭环。
2. **内置设计语言已全部规范调整**：`AntDesign`、`PrimeNG`、`Shadcn` 全部 **12 个**内置 `.Themes.<Lang>` 程序集均已添加 `[assembly: DesignLanguageThemePackage(...)]`；`Shadcn` 仅有的 3 个覆盖 `ControlTheme`（`Button`、`ResetButton`、`SubmitButton`）已全部切换为 `x:Key="{x:Type atom:...}"`；上游全仓已彻底清除 `"AtomUI.Theme.<Lang>."` 魔法字符串、`LanguageThemeKeyPrefix` 与 `GetLanguageThemeKey`。
3. **发版前发现 4 项上游自身的问题/缺口**（含 1 处生成器静默误归类 Bug、1 处旧字符串 Key 无迁移诊断风险、1 处新机制测试覆盖严重不足、1 处派生语言不启用基语言时的继承边界，外加 1 处小异常类型不一致）。这些项**不会阻塞 `Arc` 升级到 `6.3.2`**，但其中 P1 项强烈建议上游在 `6.3.2` 正式发版前（或紧随补丁版）修复。

### 1.2 需求逐项核验表

| 需求维度 | 核验结论 | 上游核心实现位置 |
| --- | --- | --- |
| 强类型程序集语言归属声明 | **通过** | `src/AtomUI.Core/Theme/Languages/DesignLanguageThemePackageAttribute.cs:9-16`（`AllowMultiple = false`） |
| AXAML 回归原生 `x:Key="{x:Type ...}"` | **通过** | `ShadcnButtonResources.axaml:4-5`、`ShadcnResetButtonResources.axaml:5-6`、`ShadcnSubmitButtonResources.axaml:5-6` |
| 编译期语言归属、规则与键校验 | **基本通过（见问题 1）** | `src/AtomUI.Generator/Registration/RegistrationModelBuilder.cs:56-88, 215-231` |
| 结构化描述符、清单 v4 与双层指纹 | **通过** | `ControlThemeExportDescriptor.cs:45-79`、`StartupManifest.cs:112-159, 264-277`、`StartupManifestCodec.cs:12`（`Version = 4`）、`RegistrationFingerprint.cs:15-27`、`ThemeSchemaRegistry.cs:441-451, 1029-1038`、`ControlThemeAssetManifest.cs:36-75` |
| Semantic PART 跨语言与跨嵌套校验 | **通过** | `SemanticThemeAssetParser.cs:60-67`、`SemanticThemeFacts.cs:54-78`、`ExternalThemeSemanticValidator.cs:13-80` |
| 运行时语言分桶、默认桶隔离与零字符串查找 | **通过** | `StartupResourceProvider.cs:77-80, 102-115, 245-271`、`StaticThemeResourceProvider.cs:49-64, 209-220, 273-276`、`DeferredControlThemeResourceProvider.cs:53-64`、`ThemeManager.ScopedControlTheme.cs:103-153` |
| 内置设计语言包全量治理 | **通过** | `src/DesignLanguages/{AntDesign,PrimeNG,Shadcn}/*.Themes.*/*Extensions.cs`（12 个程序集）及 3 个 Shadcn `ControlTheme` AXAML |
| 旧 `"AtomUI.Theme.<Lang>."` 迁移诊断 | **缺失（见问题 2）** | 无告警/错误诊断，重编后静默按普通具名资源放行 |
| 单元与集成回归测试 | **不足（见问题 3）** | 本次提交仅改写 `SemanticPartGeneratorTests.cs` 中 2 条既有测试，未新增专门测试 |

### 1.3 超出原需求的设计亮点

- **支持同键 `BasedOn="{StaticResource {x:Type atom:Foo}}"` 跨包继承默认主题**：
  - 编译期：`RegistrationModelBuilder.cs:335-336` 将满足平台覆盖条件的默认主题导出写入清单字段 `AmbientDefaultThemes`；`L918-L966` 在验证语言覆盖的同键 `BasedOn` 时自动排除自身，校验引用包的 `AmbientDefaultThemes`，并对本地 `BasedOn` 链执行环检测。
  - 运行时：`ThemeResourceOwnerBridge.cs:24-35` 将资源查找委派回应用宿主（保留应用级 `{x:Type ...}` 覆盖优先级），随后 `StartupResourceProvider.TryGetResource`（`L77-L80`）与 `StaticThemeResourceProvider.TryGetResource`（`L273-L276`）跳过语言覆盖键，自然落入默认桶而不会产生自递归。
- **自动匹配取值包自动关联主题资产**：`ControlTokenRuleRegistrationGenerator.cs:289` 与 `ControlTokenRuleRegistrationGenerator.TypeMap.cs:75` 在生成 `ControlValuePackage` 时自动挂载 `PackageMetadata.Definition`，使用 `UseShadcn()` 等新启动 API 也能自动加载语言模板包。

---

## 二、上游待修复问题与详细建议

### 问题 1（P1 · Bug）：语言主题包内独立的根 `<ControlTheme TargetType="...">` 被静默误归类为默认桶

- **源码位置**：
  - `src/AtomUI.Generator/Registration/RegistrationModelBuilder.cs:103-105`
  - `src/AtomUI.Generator/Registration/RegistrationModelBuilder.cs:173, 197-231`
  - `src/AtomUI.Generator/ThemeAssets/ThemeAssetInfo.cs:38-44`

- **问题根因**：
  `RegistrationModelBuilder.ExportLanguage` 当前实现为：
  ```csharp
  private RegistrationType? ExportLanguage(XElement element, XElement root) =>
      _language is not null && (ReferenceEquals(element, root) || ReferenceEquals(element.Parent, root)) &&
      element.Attribute(Xaml + "Key")?.Value.StartsWith("{x:Type", StringComparison.Ordinal) == true ? _language : null;
  ```
  而在 `Build()` 中（`L173, L197-L216`）：
  ```csharp
  var elements = input.IsResourceDictionary ? root.Elements() : input.IsDefaultTypedControlTheme ? new[] { root } : Enumerable.Empty<XElement>();
  ...
  var key = element.Attribute(Xaml + "Key")?.Value;
  RegistrationType? keyType = null;
  if (key is null && ReferenceEquals(element, root))
  {
      keyType = RegistrationType.From(target);
  }
  ...
  var language = ExportLanguage(element, root);
  ```

- **复现路径与后果**：
  若开发者在已标注 `[assembly: DesignLanguageThemePackage(typeof(MyLanguage))]` 的语言主题包中，沿用主控件包写法新建独立根文件（如 `SplitButton/Themes/SplitButtonTheme.axaml`）：
  ```xml
  <ControlTheme xmlns="https://github.com/avaloniaui"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:atom="https://atomui.net"
                x:Class="MyPkg.SplitButtonTheme"
                TargetType="atom:SplitButton">
      ...
  </ControlTheme>
  ```
  1. `ThemeAssetInfo.IsDefaultTypedControlTheme` 为 `true`（`x:Class` 非空且文件名匹配 `<TargetType>Theme`），进入 `elements`；
  2. 根 `<ControlTheme>` 无 `x:Key`，第 199–201 行将 `keyType` 设为 `typeof(SplitButton)`；
  3. `ExportLanguage(element, root)` 因检查 `x:Key` 必须以 `"{x:Type"` 开头而返回 **`null`**；
  4. 该覆盖模板被**静默当作无语言归属的默认主题导出**（写入 `Exports` 与 `AmbientDefaultThemes`，且 `ExternalThemeSemanticValidator` 也无法按语言归组校验）；
  5. 编译该主题包本身**完全不报错**，直到消费端应用链接/启动时才报 `Conflicting startup theme export`（若目标控件无默认主题，甚至会静默污染所有语言的默认桶）。

- **修复建议（二选一，推荐方案 1）**：
  - **方案 1（推荐，与契约 §3.4 严格一致）**：`control-registration-contracts.md` §3.4 已规定语言覆盖"`x:Key` 必须为 `{x:Type T}`"。当 `_language is not null && key is null && ReferenceEquals(element, root)` 时，在 `RegistrationModelBuilder.Build()` 中直接报编译错误（`RegistrationAmbiguousThemeExport`），提示“设计语言主题包中的覆盖 `ControlTheme` 必须置于 `<ResourceDictionary>` 内并显式声明 `x:Key="{x:Type ...}"`”，阻止静默落入默认桶。
  - **方案 2（若希望兼容独立根文件写法）**：将 `ExportLanguage` 扩展为允许 `ReferenceEquals(element, root) && element.Attribute(Xaml + "Key") is null` 返回 `_language`，并同步检查 `DeferredThemeTarget`（`L318-L320`）、`CollectCompleteResourceKeys`（`L337-L339`）及 `SemanticThemeAssetParser` 在该路径下的一致性。

---

### 问题 2（P1 · 生态迁移保护）：对遗留 `"AtomUI.Theme.<Lang>."` 字符串 Key 缺乏编译期诊断，重编后静默失效

- **源码位置**：
  - `src/AtomUI.Generator/Registration/RegistrationModelBuilder.cs:204-215`

- **问题根因**：
  - 上游在 `StartupManifestCodec.cs:12` 将清单版本升至 `4`，因此**未重编**的 6.3.1 旧二进制主题包会在应用链接/启动期触发 `Unsupported startup package manifest format; rebuild the package.`，能及时拦截。
  - **但一旦下游作者将 NuGet 引用升至 `6.3.2` 并重新编译**：如果忘了为某个包添加 `[assembly: DesignLanguageThemePackage(...)]`，或在众多 AXAML 文件中漏改了其中一处：
    ```xml
    <ControlTheme x:Key="AtomUI.Theme.Arc.AtomUI.Desktop.Controls.SplitButton"
                  TargetType="atom:SplitButton">
    ```
    在 `RegistrationModelBuilder.cs:204-215` 中，该 `key` 不以 `{` 开头，会被当作合法的普通顶层具名主题导出（`KeyType == null`, `Key == "AtomUI.Theme.Arc..."`, `Language == null`）。

- **实际后果**：
  - **0 Error、0 Warning**，编译、打包、应用启动全部绿灯；
  - 运行时 `ThemeManager.ScopedControlTheme` 已不再查询 `"AtomUI.Theme.*"` 字符串键，导致该控件的语言覆盖模板**静默失效并回退到 Ant Design 默认模板**；
  - 同时 `ExternalThemeSemanticValidator` 因 `theme.Language is null` 会跳过该模板的 Semantic PART 校验。

- **修复建议**：
  在 `RegistrationModelBuilder.Build()` 处理非标记扩展的字符串 `key`（`L210-L214` 之后）增加约 5 行检测：
  ```csharp
  if (key is not null && key.StartsWith("AtomUI.Theme.", StringComparison.Ordinal))
  {
      Error(AtomUIDiagnosticDescriptors.RegistrationAmbiguousThemeExport, input, element,
          $"legacy string language theme key '{key}' is no longer supported; declare [assembly: DesignLanguageThemePackage(...)] and use x:Key=\"{{x:Type ...}}\"");
      continue;
  }
  ```
  （若策略上更倾向温和迁移，也可以新增专用 Warning 诊断；但鉴于运行时已完全移除旧 Key 查找，**报 Error 是最安全、零静默失效的做法**。）

---

### 问题 3（P1 · 测试覆盖）：新机制缺少单元与集成回归测试

- **现状核查**：
  - 提交 `dde2bd53e` 修改的唯一测试文件是 `tests/AtomUI.Generator.Tests/SemanticParts/SemanticPartGeneratorTests.cs`（仅将原有 2 条外部语义模板测试适配为 `[assembly: DesignLanguageThemePackage(typeof(ExternalLanguage))]` + `x:Key="{x:Type ...}"`）。
  - 全 `tests/` 目录检索 `DesignLanguageThemePackage`、`FindLanguageTheme`、`LanguageThemes`、`AmbientDefaultThemes`、`StartupLanguageThemeData`、`ScopedControlThemes`，**均无针对本次重构新增的测试用例**。
  - 上游自身在 `docs/architecture/foundations/control-registration-contracts.md` §8（`L307-L313`）列出的 4 条关键验收反例，目前在测试工程中均未落地。

- **建议补齐的最小测试矩阵（建议在 `6.3.2` 正式发版前补齐核心项）**：
  1. **生成器与编译期门禁（`AtomUI.Generator.Tests`）**：
     - `[DesignLanguageThemePackage]` 指向抽象类、不可访问类型、非 `[DesignLanguage]` 或非 `DesignLanguage<TToken>` 类型时报错；
     - 包内 `[ControlTokenRule]` 使用的 `TLanguageToken` 与 `[DesignLanguageThemePackage]` 声明语言的 Token 不一致时报错；
     - 语言包内 `x:Key="{x:Type Foo}"` 与 `TargetType="Bar"` 不一致时报错；
     - 同语言包内对同一 `TargetType` 导出两份语言覆盖时报错；
     - 语言包内独立根 `<ControlTheme>`（问题 1）与旧 `"AtomUI.Theme.*"` 字符串 Key（问题 2）按预期报错；
     - 同键 `BasedOn="{StaticResource {x:Type T}}"` 命中引用包 `AmbientDefaultThemes` 时通过，自引用或跨资源循环时报错。
  2. **契约、清单与指纹（`AtomUI.Core.Tests`）**：
     - `ControlThemeExportDescriptor` 构造校验（非具体 `DesignLanguage` 或 `resourceKey != targetType` 抛 `ArgumentException`）；
     - `ControlThemeAssetDescriptor` 同一 `TargetType` 不同 `LanguageType` 产出不同编译期契约指纹与运行时资源键指纹；
     - `ControlThemeAssetManifest` 允许不同 `LanguageType` 导出同一 `typeof(Button)`，拒绝同 `(LanguageType, ResourceKey)` 冲突；
     - `StartupManifestCodec` v4 对 `LanguageThemes` 与 `AmbientDefaultThemes` 往返编解码，以及 `StartupManifestLinker` 校验跨包同 `(LanguageType, ResourceKey)` 冲突。
  3. **运行时隔离、切换与 `BasedOn`（`AtomUI.Core.Tests` / Headless UI 测试）**：
     - 同应用同时启用 `AntDesign`、`Shadcn` 与自定义第三方语言，同窗口并列及嵌套 `ThemeConfigProvider` 下，同一控件（如 `Button`）各自精确命中所属语言模板，未提供覆盖的语言正确回退默认模板；
     - 普通 `Application.TryFindResource(typeof(Button))` / `StartupResourceProvider.TryGetResource(typeof(Button))` 绝不返回语言覆盖模板；
     - 运行时动态切换设计语言触发 `ChangesScopedControlTheme` 刷新模板，且实例显式 `control.Theme` 优先级及 `ClearValue` 后恢复行为正确；
     - 运行时实测带同键 `BasedOn="{StaticResource {x:Type atom:Button}}"` 的语言覆盖，验证能正确解析基础主题对象、继承 Setter、不触发 Avalonia `ResourceDictionary` 延迟加载自递归，且保留应用级资源覆盖。

---

### 问题 4（P2 · 派生语言继承边界）：派生语言在“未启用基语言”时无法继承基语言的 `ControlTheme` 覆盖

- **源码位置**：
  - `src/AtomUI.Core/Theme/ThemeManager.ScopedControlTheme.cs:106-142`
  - `src/AtomUI.Core/Theme/Resources/StartupResourceProvider.cs:102-104, 245-253`
  - `src/AtomUI.Core/Theme/Resources/StaticThemeResourceProvider.cs:53-55, 209-216`

- **问题分析**：
  `docs/architecture/systems/theming/design-languages.md` §7（`L153-L155`）明确约定：
  > 基语言的取值包仍要登记，但不必启用基语言本身：派生语言的入口用 `new DesignLanguageBuilder<AntDesignLanguage>(language.Root)` 调用基语言取值包的 `Add…()`。

  但当前 `ThemeManager.FindLanguageTheme`（`L113-L141`）实现如下：
  ```csharp
  var language = snapshot.Language;
  for (var token = language.LanguageTokenType; token is not null && token != typeof(LanguageDesignToken); token = token.BaseType)
  {
      if (token != language.LanguageTokenType)
      {
          foreach (var candidate in snapshot.Registry.Languages)
          {
              if (candidate.LanguageTokenType == token)
              {
                  language = candidate;
                  break;
              }
          }
          if (token != language.LanguageTokenType)
          {
              continue;
          }
      }
      var languageType = language.Language.GetType();
      if (_startupResourceProvider?.FindLanguageTheme(languageType, styleKey) is { } startup) ...
  ```
  若某品牌派生语言 `BrandLanguage : DesignLanguage<BrandToken>` 派生自 `ShadcnLanguage : DesignLanguage<ShadcnToken>`（即 `BrandToken : ShadcnToken`），且应用只启用 `BrandLanguage` 而不启用 `ShadcnLanguage`（同时按文档登记了 `AtomUI.Desktop.Controls.Themes.Shadcn`）：
  - `[ControlTokenRule]` 和 `[ControlBehaviorContribution]` 均以 `LanguageTokenType`（`ShadcnToken`）为键，因此无需启用 `ShadcnLanguage` 即可沿 `BrandToken -> ShadcnToken` 正常继承；
  - 但 `LanguageThemes` 以 `LanguageType`（`ShadcnLanguage`）为键，而 `snapshot.Registry.Languages` 中不含 `ShadcnLanguage`，导致 `FindLanguageTheme` 在 `token == typeof(ShadcnToken)` 时匹配失败并 `continue`，**无法继承 `ShadcnButton` 模板，静默回退到默认 Ant Design 模板**。

- **修复建议**：
  可在 `ControlThemeExportDescriptor` / 启动清单中顺带记录（或由 `LanguageType` 映射到）对应的 `LanguageTokenType`，让运行时 `LanguageThemes` 索引与 `[ControlTokenRule]` / `[ControlBehaviorContribution]` 统一以 `(LanguageTokenType, StyleKey)` 查表；如此既保留 `[assembly: DesignLanguageThemePackage(typeof(ShadcnLanguage))]` 的作者友好声明，又彻底消除派生语言未启用基语言时的继承断链。

---

### 附带小问题（P3 · 异常类型一致性）

- **源码位置**：`src/AtomUI.Core/Theme/Resources/StaticThemeResourceProvider.cs:213`
- **说明**：
  `StaticThemeResourceProvider.ResourceTable` 构造函数中对语言覆盖采用 `LanguageThemes.Add((language, key), deferred);`，冲突时会抛原始 `ArgumentException`；而 [StartupResourceProvider.cs](file:///Users/chinboy/Projects/dotnet/AtomUIV6/src/AtomUI.Core/Theme/Resources/StartupResourceProvider.cs#L247-L250) 采用 `LanguageThemes.TryAdd(...)` 并在冲突时抛出带明确来源信息的 `ThemeSchemaException`。
- **建议**：将 `StaticThemeResourceProvider.cs:213` 同样改为 `TryAdd` 并抛出 `ThemeSchemaException`，保证两条路径的行为与诊断消息一致。

---

## 三、发版建议与下游（`AtomUI.DesignLanguages.Arc`）迁移影响

### 3.1 发版优先级建议

- **建议在 `6.3.2` 正式发版前处理**：问题 1（独立根 `<ControlTheme>` 误归类 Bug）、问题 2（旧 `"AtomUI.Theme."` 字符串 Key 编译期报错）、问题 3（核心生成器与运行时回归测试）。三项改动均局部且低风险，能有效避免下游升级踩坑。
- **可留待后续小版本迭代**：问题 4（派生语言未启用基语言时的模板继承）与附带小问题（`StaticThemeResourceProvider` 异常类型一致性）。

### 3.2 对 `AtomUI.DesignLanguages.Arc` 的影响与迁移步骤

上述 4 项均**不会阻塞** `AtomUI.DesignLanguages.Arc` 升级至 `6.3.2`。上游正式发版后，本仓库只需执行以下最小迁移：

1. 在 4 个 Arc 主题包程序集中声明 `[assembly: DesignLanguageThemePackage(typeof(ArcLanguage))]`：
   - `src/AtomUI.Controls.Themes.Arc`
   - `src/AtomUI.Desktop.Controls.Themes.Arc`
   - `src/AtomUI.Desktop.Controls.ColorPicker.Themes.Arc`
   - `src/AtomUI.Desktop.Controls.DataGrid.Themes.Arc`
2. 更新现有 2 个语言覆盖模板的 `x:Key`：
   - `src/AtomUI.Desktop.Controls.Themes.Arc/Buttons/Themes/ArcButtonResources.axaml`：`x:Key="{x:Type atom:Button}"`
   - `src/AtomUI.Desktop.Controls.Themes.Arc/SplitButton/Themes/ArcSplitButtonResources.axaml`：`x:Key="{x:Type atom:SplitButton}"`
3. 升级 `AtomUI` NuGet 包至 `6.3.2` 后全量构建并运行 `ThemeArcGallery` 回归测试验证。
