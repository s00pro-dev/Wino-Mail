using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain;

namespace s00pro.Mail.ViewModels.Data;

public sealed class CoverageCountPresetOption(
    int count,
    string displayName,
    bool isCustom = false)
{
    public int Count { get; } = count;
    public string DisplayName { get; } = displayName;
    public bool IsCustom { get; } = isCustom;

    public static CoverageCountPresetOption Custom(string displayName)
        => new(0, displayName, true);
}
