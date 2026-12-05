# ButtonGroup Semantic Part 契约

控件的公共行为见 [架构设计](overview.md)，descriptor 与模板节点的映射见 [实现原理](implementation.md#5-组合结构模型)。部件声明及类型校验沿用 [AtomUI Semantic Part 系统](https://github.com/AtomUI/AtomUI/blob/v6.3.2/docs/architecture/systems/theming/semantic-parts.md)。

## 1. Semantic Parts

### 1.1 `ButtonGroup`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `ButtonGroup` |
| Part | `root` |
| Selector | `atom\|ButtonGroup` |
| SelectorRoute | 不适用，作用于控件本身 |
| ContractType | `ButtonGroup` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 组控件 |
| 职责 | 组外观、布局与命令范围 |
| 相关 API | `Orientation`、`Variant`、`SizeType`、`CollapseLabels` |
| 相关 Token | `ButtonGroupToken`、有效 Global Token |
| 稳定性 | 隐式根语义 |

#### `item`

| 字段 | 值 |
| --- | --- |
| Owner | `ButtonGroup` |
| Part | `item` |
| Selector | `.semantic-item` |
| SelectorRoute | `> .semantic-item` |
| ContractType | `ButtonGroupItem` |
| Cardinality | `Multiple` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `true` |
| AtomUI 节点 | 直接子项或生成的顶层项容器 |
| 职责 | 一个独立的操作段 |
| 相关 API | `Items`、`ItemsSource`、`ItemContainerTheme` |
| 相关 Token | `ButtonGroupToken` 的段尺寸和内容内边距 |
| 稳定性 | 公开契约，`Since` 取首次发布此部件的控件包版本 |

#### `menuTrigger`

| 字段 | 值 |
| --- | --- |
| Owner | `ButtonGroup` |
| Part | `menuTrigger` |
| Selector | `.semantic-menu-trigger` |
| SelectorRoute | `/template/ .semantic-menu-trigger` |
| ContractType | `Control` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 默认模板的更多操作触发器 |
| 职责 | 激活更多操作并作为桌面弹层锚点 |
| 相关 API | `MoreActions`、`MoreActionsLabel` |
| 相关 Token | `ButtonGroupToken` 的触发器尺寸、有效 Global Token |
| 稳定性 | 公开契约，`Since` 取首次发布此部件的控件包版本 |

### 1.2 `ButtonGroupItem`

#### `root`

| 字段 | 值 |
| --- | --- |
| Owner | `ButtonGroupItem` |
| Part | `root` |
| Selector | `atom\|ButtonGroupItem` |
| SelectorRoute | 不适用，作用于控件本身 |
| ContractType | `ButtonGroupItem` |
| Cardinality | `Single` |
| Customization | `Root` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 操作项控件 |
| 职责 | 一个操作项的输入与可访问状态 |
| 相关 API | `Command`、`NavigateUri`、`IsActionEnabled` |
| 相关 Token | 组传入的有效尺寸和有效 Global Token |
| 稳定性 | 隐式根语义 |

#### `content`

| 字段 | 值 |
| --- | --- |
| Owner | `ButtonGroupItem` |
| Part | `content` |
| Selector | `.semantic-content` |
| SelectorRoute | `/template/ .semantic-content` |
| ContractType | `ContentPresenter` |
| Cardinality | `Single` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 当前内容呈现器 |
| 职责 | 呈现当前标签或调用方内容 |
| 相关 API | `Label`、`Content`、`ReservedLabels` |
| 相关 Token | 组段尺寸、有效排版与前景 |
| 稳定性 | 公开契约，`Since` 取首次发布此部件的控件包版本 |

#### `icon`

| 字段 | 值 |
| --- | --- |
| Owner | `ButtonGroupItem` |
| Part | `icon` |
| Selector | `.semantic-icon` |
| SelectorRoute | `/template/ .semantic-icon` |
| ContractType | `ContentPresenter` |
| Cardinality | `Optional` |
| Customization | `Selector` |
| CrossVisualRoot | `false` |
| RuntimeCreated | `false` |
| AtomUI 节点 | 当前图标呈现器 |
| 职责 | 呈现操作项图标 |
| 相关 API | `Icon`、`IsIconOnly` |
| 相关 Token | 有效 `IconSize`、段内边距 |
| 稳定性 | 公开契约，`Since` 取首次发布此部件的控件包版本 |

## 2. 部件说明

- **组 `root`** 承载普通控件样式。更改外框宽度、内边距或裁切时，验证窄宽视口、相邻段边界及焦点可见性。
- **`item`** 对每个已准备的顶层容器标记一次。作用域覆盖直接声明的项和数据生成项。适合设置外观或布局约束，应用宽度 Setter 后需复验短栏折叠、滚动范围与焦点。菜单操作由 `MenuFlyout` 负责，使用自己的菜单项样式。
- **`menuTrigger`** 的默认节点随模板常驻，动作集为空时隐藏。适合设置触发器的前景和背景等局部样式。调整尺寸或边距时，同时验证锚点、命中和相邻接缝。模板承诺更多操作时提供兼容触发器。
- **子项 `root`** 用普通 Style 定制操作段本体。修改可聚焦性、命令或尺寸时需覆盖自身激活语义与所在组的导航。
- **`content`** 始终指向当前内容。纯图标或折叠时可隐藏当前标签的呈现，保留静态 marker 和操作项名称。适合设置前景或对齐。调整布局时需证明预留文案、真实内容与命中区域仍对齐。
- **`icon`** 表示图标槽，缺图标时默认主题隐藏槽。适合设置对齐或边距。纯图标态的可读名称来自项，图标采用装饰语义。

## 3. Selector 用法

普通 Style 选择 owner，内部使用生成的专用 Style。例中的 Setter 目标类型采用 Part 声明中的最低公开类型。

```xml
<Styles xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:atom="https://atomui.net">
    <Style Selector="atom|ButtonGroup.document-actions">
        <atom:ButtonGroupItemStyle x:SetterTargetType="atom:ButtonGroupItem">
            <Setter Property="FontWeight" Value="SemiBold" />
        </atom:ButtonGroupItemStyle>
        <atom:ButtonGroupMenuTriggerStyle x:SetterTargetType="Control">
            <Setter Property="Opacity" Value="0.85" />
        </atom:ButtonGroupMenuTriggerStyle>
    </Style>
    <Style Selector="atom|ButtonGroupItem.document-share">
        <atom:ButtonGroupItemContentStyle x:SetterTargetType="ContentPresenter">
            <Setter Property="HorizontalAlignment" Value="Center" />
        </atom:ButtonGroupItemContentStyle>
    </Style>
</Styles>
```

## 4. 状态与数量语义

| 场景 | `item` | `menuTrigger` | 子项 `content`／`icon` |
| --- | --- | --- | --- |
| 默认模板、组内有动作 | 每个当前已实现的顶层项一个 | 默认有一个节点，按更多动作集合显隐 | 每项一个 `content`，默认有一个 `icon` 节点 |
| 空项集合 | 0 | 按更多动作集合显隐 | 随实际容器数量为 0 |
| 折叠、按压、禁用、菜单开合 | 对应容器和 marker 随原实例保留 | 静态 marker 保留 | 内容节点和 marker 保留，样式控制显示 |
| 容器移除或复用 | 清理原 owner marker，准备新 owner 时幂等添加 | 按当前模板计算 | 指向重新接入后的当前内容与图标槽 |

`Multiple` 在此用于运行时已实现的容器，空集合的有效数量为零。静态部件的隐藏节点仍按其声明计数。模板省略 `Optional` 部件时需满足对应的行为模板契约。[模板协作部件](implementation.md#6-生命周期与模板接入)

## 5. 定制边界

用户定制以公开 marker、生成 Style 和有效 Theme 为入口。内部高亮、测量占位、退出文案、Canvas、滚动视口和菜单会话作为模板或运行时协作对象，由其 owner 管理。更多菜单内部继续按框架菜单契约定制。

组合关系的文本模型由 [实现原理](implementation.md#5-组合结构模型) 维护，抽象 AXAML 结构以实际 `ControlTheme` 为输入由生成器抽取。本页的选择器片段表达公开契约。

## 6. 兼容性与验证

部件发布后以名称、marker、owner-relative 路由、目标类型和 cardinality 判定兼容性。换模板时验证静态 marker、真实容器准备及清理、`Optional` 分支和空集合。运行时以 AXAML 应用生成 Style，读取当前目标的 Setter 生效值，并对另一个未加作用域样式的组做对照。编译验证采用 AtomUI Semantic Part 生成诊断，运行时验证包含普通及 Arc 作用域、数据项重排和模板重套用。
