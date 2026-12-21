using Android.Content;
using Android.Views;
using Android.Widget;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.MailList;

/// <summary>
/// The mail list date group header (UIKit <c>s00proMailGroupHeaderView</c>; canvas Material pass Inbox "Today"): a Material 3
/// list subheader, label-large in the primary (accent) colour without a fill.
/// </summary>
public static class s00proMailGroupHeaderView
{
    /// <summary>A new header strip from <c>s00pro_mail_group_header.xml</c>.</summary>
    public static TextView Create(Context context, ViewGroup? parent)
    {
        var view = LayoutInflater.From(context)?.Inflate(Resource.Layout.s00pro_mail_group_header, parent, false) as TextView
            ?? throw new InvalidOperationException("s00pro_mail_group_header.xml did not inflate to a TextView.");
        RefreshTheme(view);
        return view;
    }

    /// <summary>Re-applies the primary colour (accent or theme change).</summary>
    public static void RefreshTheme(TextView view) => view.SetTextColor(s00proColors.AccentText(view.RequireContext()));
}
