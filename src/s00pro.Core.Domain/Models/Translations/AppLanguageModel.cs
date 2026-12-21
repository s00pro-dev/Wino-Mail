using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Translations;

public record AppLanguageModel(AppLanguage Language, string DisplayName, string Code);
