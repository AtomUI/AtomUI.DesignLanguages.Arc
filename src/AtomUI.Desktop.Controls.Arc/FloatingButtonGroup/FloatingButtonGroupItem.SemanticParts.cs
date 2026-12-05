using AtomUI.Theme;
using Avalonia.Controls.Presenters;

namespace AtomUI.Desktop.Controls.Arc;

[SemanticPart("content", SelectorClass = "semantic-content", ContractType = typeof(ContentPresenter), Since = "6.3.1")]
[SemanticPart("icon", SelectorClass = "semantic-icon", ContractType = typeof(ContentPresenter),
    Cardinality = SemanticPartCardinality.Optional, Since = "6.3.1")]
public sealed partial class FloatingButtonGroupItem;
