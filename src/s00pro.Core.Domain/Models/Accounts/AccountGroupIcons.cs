using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Accounts;

public static class AccountGroupIcons
{
    public static AccountGroupIcon[] All { get; } = Enum.GetValues<AccountGroupIcon>();

    /// <summary>The glyph of <paramref name="icon"/>; a value from a newer build falls back to the default icon.</summary>
    public static s00proIconGlyph GetGlyph(AccountGroupIcon icon) => icon switch
    {
        AccountGroupIcon.People => s00proIconGlyph.People,
        AccountGroupIcon.PeopleTeam => s00proIconGlyph.PeopleTeam,
        AccountGroupIcon.Briefcase => s00proIconGlyph.Briefcase,
        AccountGroupIcon.Home => s00proIconGlyph.Home,
        AccountGroupIcon.Heart => s00proIconGlyph.Heart,
        AccountGroupIcon.Globe => s00proIconGlyph.Globe,
        AccountGroupIcon.Star => s00proIconGlyph.Star,
        AccountGroupIcon.Shield => s00proIconGlyph.Shield,
        AccountGroupIcon.Cart => s00proIconGlyph.Cart,
        AccountGroupIcon.Airplane => s00proIconGlyph.Airplane,
        AccountGroupIcon.Tag => s00proIconGlyph.Tag,
        AccountGroupIcon.Folder => s00proIconGlyph.Folder,
        AccountGroupIcon.Mail => s00proIconGlyph.Mail,
        AccountGroupIcon.Lightbulb => s00proIconGlyph.Lightbulb,
        _ => s00proIconGlyph.PeopleLink
    };

    public static AccountGroupIcon Normalize(AccountGroupIcon icon)
        => Enum.IsDefined(icon) ? icon : AccountGroupIcon.PeopleLink;

    public static AccountGroupIcon FromStoredValue(int? value)
        => value is int number ? Normalize((AccountGroupIcon)number) : AccountGroupIcon.PeopleLink;

    public static string GetDisplayName(AccountGroupIcon icon) => Normalize(icon) switch
    {
        AccountGroupIcon.People => Translator.AccountGroupIcon_People,
        AccountGroupIcon.PeopleTeam => Translator.AccountGroupIcon_Team,
        AccountGroupIcon.Briefcase => Translator.AccountGroupIcon_Work,
        AccountGroupIcon.Home => Translator.AccountGroupIcon_Home,
        AccountGroupIcon.Heart => Translator.AccountGroupIcon_Heart,
        AccountGroupIcon.Globe => Translator.AccountGroupIcon_Globe,
        AccountGroupIcon.Star => Translator.AccountGroupIcon_Star,
        AccountGroupIcon.Shield => Translator.AccountGroupIcon_Shield,
        AccountGroupIcon.Cart => Translator.AccountGroupIcon_Shopping,
        AccountGroupIcon.Airplane => Translator.AccountGroupIcon_Travel,
        AccountGroupIcon.Tag => Translator.AccountGroupIcon_Tag,
        AccountGroupIcon.Folder => Translator.AccountGroupIcon_Folder,
        AccountGroupIcon.Mail => Translator.AccountGroupIcon_Mail,
        AccountGroupIcon.Lightbulb => Translator.AccountGroupIcon_Ideas,
        _ => Translator.AccountGroupIcon_LinkedPeople
    };
}
