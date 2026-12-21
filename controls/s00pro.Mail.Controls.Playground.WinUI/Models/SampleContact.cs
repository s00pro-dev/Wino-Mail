using s00pro.Mail.Controls.Core;

namespace s00pro.Mail.Controls.Playground.Models;

public sealed record SampleContact(string Name, string Address, string? LocalImagePath = null) : IContactPicture;
