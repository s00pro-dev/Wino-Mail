using System.Collections.Generic;

namespace s00pro.Core.Requests.Category;

public sealed record MailCategoryMessageUpdateTarget(string MessageId, IReadOnlyList<string> CategoryNames);
