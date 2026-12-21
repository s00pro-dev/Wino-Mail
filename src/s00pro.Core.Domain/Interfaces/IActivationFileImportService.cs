using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Calendar;
using s00pro.Core.Domain.Models.Contacts;

namespace s00pro.Core.Domain.Interfaces;

public interface IActivationFileImportService
{
    Task<CalendarEventComposeNavigationArgs?> ImportCalendarEventAsync(
        IReadOnlyList<string> filePaths,
        CancellationToken cancellationToken = default);

    Task<ContactImportDraft?> ImportContactAsync(
        IReadOnlyList<string> filePaths,
        CancellationToken cancellationToken = default);
}
