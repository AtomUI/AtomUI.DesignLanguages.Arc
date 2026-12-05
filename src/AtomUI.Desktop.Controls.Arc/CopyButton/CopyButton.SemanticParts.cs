using AtomUI.Theme;
using Avalonia.Controls;
using CopyTextBlock = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls.Arc;

[SemanticPart("surface", SelectorClass = "semantic-surface", ContractType = typeof(Border), Since = "6.3.1")]
[SemanticPart("label", SelectorClass = "semantic-label", ContractType = typeof(CopyTextBlock), Since = "6.3.1")]
[SemanticPart("glyph", SelectorClass = "semantic-glyph", ContractType = typeof(Grid), Since = "6.3.1")]
public sealed partial class CopyButton;
