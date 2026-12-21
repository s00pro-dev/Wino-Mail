#nullable enable

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Platform;
using s00pro.Core.Domain.Models.Settings;

namespace s00pro.Mail.ViewModels.Settings;

/// <summary>Gives <see cref="SettingsCatalog"/> the platform capabilities and the s00pro Intelligence entitlement rule on every head.</summary>
public sealed class SettingsCatalogInitializer(IServiceProvider services) : IStartupInitializer
{
    public Task InitializeAsync()
    {
        SettingsCatalog.Configure(services.GetService<IPlatformCapabilities>() ?? new PlatformCapabilities(),
            () => false);
        return Task.CompletedTask;
    }
}
