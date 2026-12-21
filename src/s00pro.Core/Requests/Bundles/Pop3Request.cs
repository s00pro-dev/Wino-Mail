using System;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Core.Requests.Bundles;

public sealed record Pop3Request(Func<CancellationToken, Task> ExecuteAsync);

public sealed record Pop3RequestBundle(
    Pop3Request NativeRequest,
    IRequestBase Request,
    IUIChangeRequest UIChangeRequest) : IRequestBundle<Pop3Request>
{
    public string BundleId { get; set; } = Guid.NewGuid().ToString();
}
