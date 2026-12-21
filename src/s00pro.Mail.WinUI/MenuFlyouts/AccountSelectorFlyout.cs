using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Mail.Controls.ContextFlyout;
using s00pro.Mail.Controls.Core.ContextFlyout;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;

namespace s00pro.MenuFlyouts;

public partial class AccountSelectorFlyout : s00proContextFlyout, IDisposable
{
    private readonly IEnumerable<MailAccount> _accounts;
    private readonly Func<MailAccount, Task> _onItemSelection;

    public AccountSelectorFlyout(IEnumerable<MailAccount> accounts, Func<MailAccount, Task> onItemSelection)
    {
        _accounts = accounts.ToArray();
        _onItemSelection = onItemSelection;

        ItemsSource = _accounts
            .Select(account => (ContextFlyoutMenuEntry)new ContextFlyoutCommandEntry
            {
                Text = $"{account.Name} ({account.Address})",
                Icon = new ContextFlyoutIcon(s00proIconGlyphs.GetGlyph(s00proIconGlyph.Person)),
                Command = new AsyncRelayCommand(() => SelectAccountAsync(account)),
                AutomationId = $"AccountSelector_{account.Id:N}"
            })
            .ToArray();
    }

    public void Dispose() => Hide();

    private async Task SelectAccountAsync(MailAccount account)
    {
        await _onItemSelection(account);
        Dispose();
    }
}
