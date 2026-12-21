using System;

namespace s00pro.Core.Activation;

public static class s00proProtocolActivationResolver
{
    public static bool IsBillingSuccess(Uri? uri)
    {
        return uri != null &&
               string.Equals(uri.Scheme, "s00pro", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(uri.Host, "billing", StringComparison.OrdinalIgnoreCase) &&
               string.Equals(uri.AbsolutePath, "/success", StringComparison.OrdinalIgnoreCase) &&
               string.IsNullOrEmpty(uri.Query) &&
               string.IsNullOrEmpty(uri.Fragment);
    }
}
