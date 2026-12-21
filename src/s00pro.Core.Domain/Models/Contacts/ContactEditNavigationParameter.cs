using System;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Models.Contacts;

public record ContactEditNavigationParameter(Guid? ContactId = null, ContactImportDraft? ImportDraft = null);

public sealed record ContactImportDraft(
    AccountContact Contact,
    byte[]? PhotoBytes = null,
    bool HasUnsupportedContent = false);
