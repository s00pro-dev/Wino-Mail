using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Reader;

public class SortingOption
{
    public SortingOptionType Type { get; set; }
    public string Title { get; set; }

    public SortingOption(string title, SortingOptionType type)
    {
        Title = title;
        Type = type;
    }
}
