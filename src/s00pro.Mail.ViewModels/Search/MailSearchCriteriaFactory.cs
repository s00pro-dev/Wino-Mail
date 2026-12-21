using System;
using System.Collections.Generic;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.MailItem;
using s00pro.Mail.Controls.Core.SearchBar;

namespace s00pro.Mail.ViewModels.Search;

public static class MailSearchCriteriaFactory
{
    public static MailSearchCriteria Create(
        string query,
        SearchBarReach reach,
        MailSearchScope scope,
        MailSearchFilters filters,
        DateTime localNow,
        IReadOnlyList<Guid> folderIds,
        IReadOnlyList<Guid> accountIds)
    {
        filters ??= MailSearchFilters.Empty;

        var online = reach == SearchBarReach.IncludeServer;
        var (afterUtc, beforeUtc) = filters.ResolveUtcRange(localNow);

        return new MailSearchCriteria(
            (query ?? string.Empty).Trim(),
            online ? SearchMode.Online : SearchMode.Local,
            scope,
            online ? MailSearchReach.IncludeServer : MailSearchReach.DownloadedOnly,
            filters.Sender.Trim(),
            filters.Subject.Trim(),
            afterUtc,
            beforeUtc,
            filters.HasAttachments,
            filters.ReadStatus,
            filters.IsFlagged,
            folderIds,
            accountIds);
    }
}
