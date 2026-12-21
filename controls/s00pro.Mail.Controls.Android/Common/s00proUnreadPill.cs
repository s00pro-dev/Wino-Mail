using Android.Content;
using Android.Graphics.Drawables;
using Android.Runtime;
using Android.Util;
using Android.Views;
using Android.Widget;
using s00pro.Mail.Controls.Core;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.Common;

/// <summary>
/// The count badge (canvas Components "count badge"; UIKit <c>s00proUnreadPill</c>): an accent pill with the count in
/// on-accent text, or with <see cref="IsSubtle"/> the plain secondary count used by unselected folder rows. Hidden at 0.
/// Usable from XML as <c>com.s00promail.controls.s00proUnreadPill</c>.
/// </summary>
[Register("com.s00promail.controls.s00proUnreadPill")]
public class s00proUnreadPill : TextView
{
    private int _count;
    private bool _isSubtle;

    public s00proUnreadPill(Context context) : base(context) => Initialize();
    public s00proUnreadPill(Context context, IAttributeSet? attrs) : base(context, attrs) => Initialize();
    protected s00proUnreadPill(IntPtr handle, JniHandleOwnership transfer) : base(handle, transfer) { }

    private void Initialize()
    {
        Gravity = GravityFlags.Center;
        SetIncludeFontPadding(false);
        SetSingleLine(true);
        Refresh();
    }

    public int Count
    {
        get => _count;
        set { _count = value; Refresh(); }
    }

    /// <summary>Plain secondary text without the accent fill.</summary>
    public bool IsSubtle
    {
        get => _isSubtle;
        set { _isSubtle = value; Refresh(); }
    }

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        s00proColors.AccentChanged += AccentChanged;
        Refresh();
    }

    protected override void OnDetachedFromWindow()
    {
        s00proColors.AccentChanged -= AccentChanged;
        base.OnDetachedFromWindow();
    }

    private void AccentChanged(object? sender, EventArgs args) => Refresh();

    private void Refresh()
    {
        if (Context is not { } context) return;
        Visibility = _count > 0 ? ViewStates.Visible : ViewStates.Gone;
        Text = s00proControlText.UnreadPill(_count);
        if (_isSubtle)
        {
            Background = null;
            SetMinWidth(0);
            SetMinHeight(0);
            SetPadding(0, 0, 0, 0);
            SetTextSize(ComplexUnitType.Sp, 13);
            Typeface = global::Android.Graphics.Typeface.Default;
            SetTextColor(s00proColors.SecondaryText(context));
            return;
        }
        var pill = new GradientDrawable();
        pill.SetColor(s00proColors.Accent(context));
        pill.SetCornerRadius(s00proUnits.DpF(context, 10));
        Background = pill;
        SetMinWidth(s00proUnits.Dp(context, 22));
        SetMinHeight(s00proUnits.Dp(context, 20));
        int horizontal = s00proUnits.Dp(context, 7);
        SetPadding(horizontal, 0, horizontal, 0);
        SetTextSize(ComplexUnitType.Sp, 11);
        Typeface = global::Android.Graphics.Typeface.Create("sans-serif-medium", global::Android.Graphics.TypefaceStyle.Normal);
        SetTextColor(s00proColors.OnAccent(context));
    }
}
