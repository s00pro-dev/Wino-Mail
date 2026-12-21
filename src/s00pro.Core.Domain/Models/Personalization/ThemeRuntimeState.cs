using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Personalization;

public sealed record ThemeRuntimeState(
    Guid? ThemeId,
    Guid EffectiveThemeId,
    string AccentColor,
    ApplicationElementTheme ElementTheme);
