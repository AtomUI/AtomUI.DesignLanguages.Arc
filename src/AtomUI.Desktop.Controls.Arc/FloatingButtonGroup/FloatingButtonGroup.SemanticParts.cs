using AtomUI.Theme;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls.Arc;

[SemanticPart("tray", SelectorClass = "semantic-tray", ContractType = typeof(Border), Since = "6.3.1")]
[SemanticPart("highlight", SelectorClass = "semantic-highlight", ContractType = typeof(Border), Since = "6.3.1")]
[SemanticPart("item", SelectorClass = "semantic-item", SelectorRoute = "> .semantic-item",
    ContractType = typeof(FloatingButtonGroupItem), Cardinality = SemanticPartCardinality.Multiple,
    RuntimeCreated = true, Since = "6.3.1")]
[SemanticPart("separator", SelectorClass = "semantic-separator", SelectorRoute = "> .semantic-separator",
    ContractType = typeof(FloatingButtonGroupSeparator), Cardinality = SemanticPartCardinality.Multiple,
    RuntimeCreated = true, Since = "6.3.1")]
public sealed partial class FloatingButtonGroup;
