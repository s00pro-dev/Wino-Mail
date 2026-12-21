using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Accounts;
using s00pro.Mail.ViewModels.Data;

namespace s00pro.Core.ViewModels.Data;

public partial class MergedAccountProviderDetailViewModel : ObservableObject, IAccountProviderDetailViewModel
{
    public MailAccount Account => null;

    public List<AccountProviderDetailViewModel> HoldingAccounts { get; }
    public MergedInbox MergedInbox { get; }

    public string AccountAddresses => string.Join(", ", HoldingAccounts.Select(a => a.Account.Address));

    public Guid StartupEntityId => MergedInbox.Id;

    public string StartupEntityTitle => MergedInbox.Name;

    public int Order => 0;

    public IProviderDetail ProviderDetail { get; set; }

    public string StartupEntityAddresses => AccountAddresses;

    public int HoldingAccountCount => HoldingAccounts.Count;

    public string? ColorKey => AccountGroupColors.Normalize(MergedInbox?.ColorKey);

    public s00proIconGlyph IconGlyph => AccountGroupIcons.GetGlyph(MergedInbox?.Icon ?? AccountGroupIcon.PeopleLink);

    /// <summary>"Account group · N accounts", with the folder behavior when the folders are combined.</summary>
    public string DescriptionText => MergedInbox?.CombineFolders == true
        ? $"{AccountGroupPresentation.GetAccountCountText(HoldingAccountCount)} · {Translator.AccountGroup_CombinedFolders}"
        : AccountGroupPresentation.GetAccountCountText(HoldingAccountCount);

    public MergedAccountProviderDetailViewModel(MergedInbox mergedInbox, List<AccountProviderDetailViewModel> holdingAccounts)
    {
        MergedInbox = mergedInbox;
        HoldingAccounts = holdingAccounts;
    }
}
