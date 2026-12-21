namespace s00pro.Mail.Controls.Core.IntelligenceTileBar;

public sealed record s00proIntelligenceTile(
    s00proIntelligenceTileKind Kind,
    string IconGlyph,
    string Label,
    string Description,
    bool IsWarning = false);