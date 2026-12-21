#if DEBUG
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Mail.Android.Views.Settings;

/// <summary>Opens a dialog of the dialog service without awaiting it (Debug builds; <see cref="SettingsDebugActivity"/>).</summary>
public static class SettingsDebugDialogs
{
    public static void Open(IServiceProvider services, string name)
    {
        var dialogs = services.GetRequiredService<IMailDialogService>();
        Task task = name switch
        {
            "confirm" => dialogs.ShowConfirmationDialogAsync("Question", "Title", "Confirm"),
            "alias" => dialogs.ShowCreateAccountAliasDialogAsync(),
            "category" => dialogs.ShowEditMailCategoryDialogAsync(),
            "signature" => dialogs.ShowSignatureEditorDialog(),
            "reorder" => ReorderAsync(services, dialogs),
            "folders" => FoldersAsync(services, dialogs),
            "login" => dialogs.Shows00proAccountLoginDialogAsync(),
            "register" => dialogs.Shows00proAccountRegistrationDialogAsync(),
            "secret" => dialogs.Shows00proAccountSyncSecretDialogAsync(new s00pro.Core.Domain.Models.Accounts.SyncSnapshotSecretRequest(false, false, false)),
            "secretnew" => dialogs.Shows00proAccountSyncSecretDialogAsync(new s00pro.Core.Domain.Models.Accounts.SyncSnapshotSecretRequest(true, true, false)),
            "certificate" => dialogs.ShowServerCertificateTrustDialogAsync(SampleCertificatePrompt(dangerous: false)),
            "certificate-dangerous" => dialogs.ShowServerCertificateTrustDialogAsync(SampleCertificatePrompt(dangerous: true)),
            "text" => dialogs.ShowTextInputDialogAsync("Text", "Title", "Description", "OK"),
            _ => Task.CompletedTask
        };
        _ = Observe(task, name);
    }

    private static async Task ReorderAsync(IServiceProvider services, IMailDialogService dialogs)
    {
        var accounts = await services.GetRequiredService<IAccountService>().GetAccountsAsync();
        var items = new System.Collections.ObjectModel.ObservableCollection<IAccountProviderDetailViewModel>(
            accounts.Select(account => (IAccountProviderDetailViewModel)new s00pro.Mail.ViewModels.Data.AccountProviderDetailViewModel(
                services.GetRequiredService<IKnownImapProviderCatalog>().GetProviderDetail(account.ProviderType), account)));
        await dialogs.ShowAccountReorderDialogAsync(items);
    }

    private static async Task FoldersAsync(IServiceProvider services, IMailDialogService dialogs)
    {
        var account = (await services.GetRequiredService<IAccountService>().GetAccountsAsync()).FirstOrDefault();
        if (account is not null) await dialogs.HandleSystemFolderConfigurationDialogAsync(account.Id, services.GetRequiredService<IFolderService>());
    }

    private static s00pro.Core.Domain.Models.Connectivity.ServerCertificateTrustPrompt SampleCertificatePrompt(bool dangerous)
        => s00pro.Core.Domain.Models.Connectivity.ServerCertificateTrustPrompt.From(new s00pro.Core.Domain.Models.Connectivity.MailServerCertificateFailure
        {
            Protocol = s00pro.Core.Domain.Enums.MailServerProtocol.Imap,
            Host = "imap.example.test",
            Port = 993,
            PolicyErrors = System.Net.Security.SslPolicyErrors.RemoteCertificateChainErrors,
            Subject = "CN=imap.example.test",
            SubjectAlternativeNames = "DNS Name=imap.example.test",
            Issuer = "CN=Example Test CA",
            ValidFromUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            ValidToUtc = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CertificateSha256 = new string('A', 64),
            Tier = dangerous ? s00pro.Core.Domain.Enums.MailServerCertificateTrustTier.Dangerous : s00pro.Core.Domain.Enums.MailServerCertificateTrustTier.Normal,
            Problems = dangerous
                ? s00pro.Core.Domain.Enums.MailServerCertificateProblem.UntrustedRoot | s00pro.Core.Domain.Enums.MailServerCertificateProblem.Revoked
                : s00pro.Core.Domain.Enums.MailServerCertificateProblem.UntrustedRoot
        });

    private static async Task Observe(Task task, string name)
    {
        try { await task; Serilog.Log.Information("Debug dialog {Name} closed.", name); }
        catch (Exception exception) { Serilog.Log.Warning(exception, "Debug dialog {Name} failed.", name); }
    }
}
#endif
