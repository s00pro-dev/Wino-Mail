using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Models.Personalization;

// Mica - Acrylic.
public class SystemAppTheme : PreDefinedAppTheme
{
    public SystemAppTheme(string themeName, Guid id) : base(themeName, id, "") { }

    public override AppThemeType AppThemeType => AppThemeType.System;
}
