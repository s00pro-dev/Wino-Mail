using s00pro.Core.Domain.Interfaces;

namespace s00pro.Messaging.UI;
public record ThumbnailAdded(string Email): IUIMessage;
