using System.Collections.Generic;
using System.Threading.Tasks;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Translations;

namespace s00pro.Core.Domain.Interfaces;

public interface ITranslationService : IInitializeAsync
{
    Task InitializeLanguageAsync(AppLanguage language, bool ignoreCurrentLanguageCheck = false);
    List<AppLanguageModel> GetAvailableLanguages();
    AppLanguageModel CurrentLanguageModel { get; }
}
