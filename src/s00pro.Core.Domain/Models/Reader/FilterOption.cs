using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Reader;

public class FilterOption
{
    public FilterOptionType Type { get; set; }
    public string Title { get; set; }

    public FilterOption(string title, FilterOptionType type)
    {
        Title = title;
        Type = type;
    }
}
