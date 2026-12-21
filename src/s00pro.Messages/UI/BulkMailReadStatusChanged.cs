using System;
using System.Collections.Generic;

namespace s00pro.Messaging.UI;

public record BulkMailReadStatusChanged(IReadOnlyList<Guid> UniqueIds);
