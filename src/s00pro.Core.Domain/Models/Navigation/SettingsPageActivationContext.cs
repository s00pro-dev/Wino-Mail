#nullable enable

using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Navigation;

public sealed record SettingsPageActivationContext(s00proPage TargetPage, object? PageParameter = null);
