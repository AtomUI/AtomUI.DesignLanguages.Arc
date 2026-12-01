# 需求：重构多设计语言 `ControlTheme` 注册机制，取消 `"AtomUI.Theme.<Language>.<Type.FullName>"` 魔法字符串 Key

- **目标上游**：`AtomUI`（`AtomUI.Core`、`AtomUI.Generator`、内置设计语言主题包如 `AtomUI.Desktop.Controls.Themes.Shadcn`）
- **提出背景**：`AtomUI.DesignLanguages.Arc` 在基于 AtomUI `6.3.1` 实现多设计语言控件模板覆盖时暴露的框架契约问题
- **基线版本**：AtomUI `6.3.1` / Avalonia `12.2.0`

---

## 一、背景与现状问题

在 AtomUI 6.3.x 的多设计语言体系中，除了默认控件包（如 `AtomUI.Desktop.Controls`）提供基础 `ControlTheme` 外，各设计语言主题包（如内置的 `AtomUI.Desktop.Controls.Themes.Shadcn`，以及生态/第三方设计语言包 `AtomUI.Desktop.Controls.Themes.Arc`）在需要调整视觉树结构、测量、遮挡或层叠关系时，会导出语言级覆盖 `ControlTheme`。

当前框架采用的实现方式是：**将所有语言覆盖模板与普通默认模板扁平注册到同一张资源表中，再通过固定格式的字符串 `x:Key` 在运行时区隔**：

- **AXAML 现状**（包括内置 `Shadcn` 和生态 `Arc` 均如此）：
  ```xml
  <!-- AtomUI.Desktop.Controls.Themes.Shadcn -->
  <ControlTheme x:Key="AtomUI.Theme.Shadcn.AtomUI.Desktop.Controls.Button" TargetType="atom:Button" />
  <ControlTheme x:Key="AtomUI.Theme.Shadcn.AtomUI.Desktop.Controls.SubmitButton" TargetType="atom:SubmitButton" />
  <ControlTheme x:Key="AtomUI.Theme.Shadcn.AtomUI.Desktop.Controls.ResetButton" TargetType="atom:ResetButton" />

  <!-- AtomUI.Desktop.Controls.Themes.Arc -->
  <ControlTheme x:Key="AtomUI.Theme.Arc.AtomUI.Desktop.Controls.Button" TargetType="atom:Button" />
  <ControlTheme x:Key="AtomUI.Theme.Arc.AtomUI.Desktop.Controls.SplitButton" TargetType="atom:SplitButton" />
  ```
- **运行时查找现状**（`AtomUI.Core` / `ThemeManager`）：
  ```csharp
  private const string LanguageThemeKeyPrefix = "AtomUI.Theme.";

  private static string GetLanguageThemeKey(string language, Type type)
      => "AtomUI.Theme." + language + "." + type.FullName;
  ```
  同时 `ThemeManager.CollectExportedLanguageTargetNames` 对导出资源键按 `"AtomUI.Theme."` 前缀与 `IndexOf('.')` 进行字符串切分，以此发现受管作用域控件类型。

随着内置设计语言与第三方设计语言生态（如 Arc）的落地，这种魔法字符串编码方式暴露出明显缺陷：

1. **缺乏编译期类型安全与重构保护**：语言名与控件 CLR `FullName` 全靠手写字符串；控件重命名、迁移命名空间或拼错语言 ID 时无法在编译期报错，只会在运行时静默回退到默认主题。
2. **命名冗余且不符合 Avalonia / AtomUI 控件开发规范**：出现 `AtomUI.Theme.Arc.AtomUI.Desktop.Controls.SplitButton` 这种双重 `AtomUI.` 前缀拼接，阅读和维护成本高，与普通控件主题 `x:Key="{x:Type atom:SplitButton}"` 的写法割裂。
3. **IDE 静态检查持续误报**：Rider / Visual Studio 无法感知 `ThemeManager` 在运行时按字符串拼接定位该资源，会在 AXAML 编辑器中对 `x:Key` 标黄告警（未引用的资源 Key / 命名不规范）。
4. **运行时和清单数据结构脆弱**：依赖字符串前缀约定切分语言 ID 和目标类型名，不仅在查询/切换时产生不必要的字符串拼接，也让 `StartupAssetData`、`ControlThemeAssetDescriptor`、`ControlThemeExportDescriptor` 缺少一等的结构化语言归属字段。

---

## 二、需求目标（方案 A）

**让设计语言主题包中的覆盖模板回归 Avalonia 原生写法 `x:Key="{x:Type ...}"`，由编译期元数据与运行时按设计语言分区注册承接作用域解析，彻底淘汰 `"AtomUI.Theme.<Language>.<Type.FullName>"` 字符串 Key。**

### 核心目标
1. **AXAML 写法统一**：设计语言主题包中的覆盖 `ControlTheme` 直接写作：
   ```xml
   <ControlTheme x:Key="{x:Type atom:SplitButton}" TargetType="atom:SplitButton">
       ...
   </ControlTheme>
   ```
2. **编译期强校验**：在构建期校验语言归属、`x:Key` 与 `TargetType` 一致性，以及同一设计语言下是否存在重复覆盖。
3. **运行时语言隔离与零字符串拼接**：同一应用同时加载多个设计语言（如默认 AntDesign + Shadcn + Arc）及嵌套 `ThemeConfigProvider` 时，各语言的 `{x:Type TControl}` 互不冲突、不覆盖默认桶，按 `(LanguageId, StyleKey)` 结构化查表。
4. **内置包同步治理**：同步迁移 `Shadcn` 等内置设计语言包，消除历史错误示范。

---

## 三、详细设计要求

### 1. 设计语言主题包的语言归属声明（编译期）

主题包工程需要显式、强类型地声明自身归属的设计语言（建议以程序集特性为主，MSBuild 工程属性作为可选配置）：

- **方式 1（推荐，强类型）**：程序集级特性
  ```csharp
  [assembly: DesignLanguageThemePackage(typeof(ArcLanguage))]
  ```
- **方式 2（MSBuild 工程属性，配合生成器校验）**：
  ```xml
  <PropertyGroup>
      <AtomUIDesignLanguage>Arc</AtomUIDesignLanguage>
  </PropertyGroup>
  ```

**编译期校验规则（`AtomUI.Generator`）**：
- 若程序集包含 `[ControlTokenRule]`，生成器须校验声明的设计语言与规则中的 `TLanguageToken` 所对应的设计语言一致，不一致则报编译错误。
- 当主题包已声明为某设计语言主题包时，其下导出的 `ControlTheme`（`x:Key="{x:Type T}"`）自动归类为该设计语言的覆盖主题资产，不再进入全局默认 `{x:Type T}` 桶。
- 校验 `x:Key` 指向的控件类型与 `TargetType` 匹配；同一设计语言、同一 `StyleKey` 存在多个导出时，在编译期或启动合并期报明确错误（禁止静默覆盖）。

### 2. 生成器与启动清单格式（`AtomUI.Generator` + `AtomUI.Core`）

- **`ControlThemeResourceRegistration` / `ControlThemeExportDescriptor` / `StartupAssetData`**：
  - 为语言级 `ControlTheme` 资产增加结构化的 `LanguageId`（默认控件主题包为 `null` 或空，表示默认基础桶）。
  - `ResourceKey` 保留强类型 `Type`（如 `typeof(SplitButton)`），不再序列化为 `"s:AtomUI.Theme.Arc.AtomUI.Desktop.Controls.SplitButton"` 这类字符串键。
  - 对应 `ControlPackageManifest` schema 版本与 `ResourceKeySchemaFingerprint` 同步演进。
- **语义契约分析（`AtomUI.SemanticThemeFacts`）**：
  - 同步改为按 `(LanguageId, TargetType)` 标识替换模板，继续完整执行 Semantic PART 校验（marker 数量、类型与路由检查）。

### 3. 运行时资源解析（`StartupResourceProvider` + `StaticThemeResourceProvider` + `ThemeManager`）

- **按语言分桶存储**：
  - **默认桶**：存普通控件包导出的 `{x:Type T}` 资源（行为与现有完全一致）。
  - **语言覆盖桶**：按 `LanguageId -> Dictionary<Type, StartupAssetEntry>`（以及 `StaticThemeResourceProvider` 的等价结构）独立索引，**不暴露给普通未指定语言的 `TryGetResource(typeof(T), ...)` 查找**，防止不同语言包互相覆盖默认主题。
- **`ThemeManager` 查询重构**：
  - 移除或降级 `GetLanguageThemeKey(language, type)` 与 `CollectExportedLanguageTargetNames` 的字符串解析逻辑；
  - `TryGetLanguageTheme(string languageId, Type styleKey, out ControlTheme? theme)`、`HasLanguageThemeExport(string languageId, Type styleKey)`、`ChangesScopedControlTheme(...)` 直接按 `(languageId, styleKey)` 结构化查表；
  - `_managedScopedThemeTypes` 直接从语言覆盖桶的 `Type` 键集合收集，不再解析字符串。
- **`BasedOn` 与局部作用域安全**：
  - 因为语言覆盖桶与默认桶物理隔离，语言级 `ControlTheme` 内部通过 `ResourceInclude` 复用共享外观，或后续继承默认 `{x:Type T}` 时，不会产生自我递归查找。
  - `ThemeConfigProvider` 嵌套不同设计语言、以及运行时在 AntDesign / Shadcn / Arc 间动态切换时，作用域切换与资源刷新逻辑保持一致。

### 4. 兼容性与过渡策略

- **内置设计语言包同步迁移**：
  - 迁移 `AtomUI.Desktop.Controls.Themes.Shadcn`（`ShadcnButtonResources.axaml`、`ShadcnResetButtonResources.axaml`、`ShadcnSubmitButtonResources.axaml`）及其他任何使用 `"AtomUI.Theme.*"` 字符串 Key 的内置主题包，统一改为 `x:Key="{x:Type ...}"`。
- **对旧写法的兼容与弃用诊断（建议至少保留一个过渡版本）**：
  - 若第三方包尚未升级仍写了 `x:Key="AtomUI.Theme.<Lang>.<FullName>"`：`AtomUI.Generator` 输出明确的 Warning（如 `ATOMUIREGxxx`）提示迁移至语言包声明 + `x:Key="{x:Type ...}"`；
  - 过渡期内运行时可保留旧 Key 回退读取（或直接在大版本中移除，由上游版本策略决定）。
- **下游生态迁移（如 `AtomUI.DesignLanguages.Arc`）**：
  - 上游发布后，下游只需在 `AtomUI.Desktop.Controls.Themes.Arc` 添加设计语言主题包声明，并将 `ArcButtonResources.axaml`、`ArcSplitButtonResources.axaml` 的 `x:Key` 改为 `{x:Type atom:Button}` 与 `{x:Type atom:SplitButton}`。

---

## 四、验收标准

1. **AXAML 规范性**：`Shadcn` 等内置语言包及生态 `Arc` 包中所有语言级 `ControlTheme` 均使用 `x:Key="{x:Type atom:...}"`，全仓库不再出现 `"AtomUI.Theme.<Lang>."` 字符串 Key，Rider/VS 无未引用资源误报。
2. **多语言共存与隔离**：同一应用同时注册 `AntDesign`、`Shadcn`、`Arc`，同一窗口中并排挂载不同语言的 `ThemeConfigProvider`，同一控件（如 `Button`、`SplitButton`）各自精确命中所属语言的模板，互不串扰；未提供覆盖模板的语言正确回退默认模板。
3. **动态切换与显式 `Theme` 优先级**：运行时切换设计语言时，`ChangesScopedControlTheme` 正确触发模板刷新；实例上显式设置的 `control.Theme` 优先级不被破坏。
4. **编译期门禁与 AOT**：
   - 错误的语言声明、重复覆盖同一 `(LanguageId, StyleKey)`、`x:Key` 与 `TargetType` 不匹配均在编译期拦截；
   - 保持 `IsTrimmable` / `IsAotCompatible` 兼容，零反射按字符串查找类型。
5. **契约与回归测试**：`AtomUI.Core`、`AtomUI.Generator`、`AtomUI.Desktop.Controls.Themes.Shadcn` 对应契约测试与 Semantic PART 校验全部通过。
