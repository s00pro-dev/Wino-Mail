using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Printing;

namespace s00pro.Mail.WinUI.Interfaces;

public interface IWindowsPrintService
{
    Task<PrintingResult> PrintAsync(nint windowHandle, string printTitle,
        Func<MailPrintOptions, Task<Stream>> renderPdfStreamAsync,
        CancellationToken cancellationToken = default);
}
