using AtomUI.Theme;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls.Arc;

[SemanticPart("item", SelectorClass = "semantic-item", SelectorRoute = "> .semantic-item",
    ContractType = typeof(ButtonGroupItem), Cardinality = SemanticPartCardinality.Multiple,
    RuntimeCreated = true, Since = "6.3.1")]
[SemanticPart("menuTrigger", SelectorClass = "semantic-menu-trigger", ContractType = typeof(Control),
    Cardinality = SemanticPartCardinality.Optional, Since = "6.3.1")]
public sealed partial class ButtonGroup;
