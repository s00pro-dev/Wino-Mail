using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Personalization;

public sealed record CustomThemeSaveRequest(
    Guid? ThemeId,
    string Name,
    string AccentColorHex,
    byte[]? WallpaperData,
    CustomThemePalette? LightPalette,
    CustomThemePalette? DarkPalette,
    ThemeWallpaperFit WallpaperFit,
    ThemeWallpaperAlignment WallpaperAlignment);
