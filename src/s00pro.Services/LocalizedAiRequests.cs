#nullable enable

namespace s00pro.Services;

internal sealed record LocalizedRewriteRequest(
    string Html,
    string Mode,
    string Language,
    string Context);
