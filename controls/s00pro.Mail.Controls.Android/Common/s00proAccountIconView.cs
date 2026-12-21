using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Runtime;
using Android.Util;
using Android.Views;
using Android.Widget;
using s00pro.Mail.Controls.Core.AccountIcon;
using s00pro.Presentation.Controls;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.Common;

/// <summary>
/// An account avatar with its provider (canvas Components, "Avatar with provider"; UIKit <c>s00proAccountIconView</c>):
/// the profile picture when enabled and present, otherwise the initials on the account colour, with the provider glyph
/// on a small white tile in the bottom-trailing corner. Usable from XML as <c>com.s00promail.controls.s00proAccountIconView</c>.
/// </summary>
[Register("com.s00promail.controls.s00proAccountIconView")]
public class s00proAccountIconView : FrameLayout
{
    private static readonly Dictionary<string, Bitmap?> Pictures = new(StringComparer.Ordinal);
    private s00proContactPicture? _picture;
    private s00proIconView? _badge;
    private IAccountIconInfo? _account;
    private string? _displayName;
    private double _sizeDp = 40;
    private bool _isProfilePictureEnabled = true;
    private bool _showsProvider = true;

    public s00proAccountIconView(Context context) : base(context) => Initialize(context);
    public s00proAccountIconView(Context context, IAttributeSet? attrs) : base(context, attrs) => Initialize(context);
    protected s00proAccountIconView(IntPtr handle, JniHandleOwnership transfer) : base(handle, transfer) { }

    private void Initialize(Context context)
    {
        SetClipChildren(false);
        _picture = new s00proContactPicture(context);
        AddView(_picture, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent, GravityFlags.Center));
        _badge = new s00proIconView(context) { Colorful = false };
        var tile = new GradientDrawable();
        tile.SetColor(Color.White);
        tile.SetCornerRadius(s00proUnits.DpF(context, 4));
        tile.SetStroke(s00proUnits.Dp(context, 1), new Color(0, 0, 0, 26));
        _badge.Background = tile;
        _badge.SetTextColor(new Color(0x1B, 0x1B, 0x1B));
        AddView(_badge);
        ImportantForAccessibility = ImportantForAccessibility.No;
        Refresh();
    }

    public double Size
    {
        get => _sizeDp;
        set { _sizeDp = value; Refresh(); }
    }

    public bool IsProfilePictureEnabled
    {
        get => _isProfilePictureEnabled;
        set { _isProfilePictureEnabled = value; Refresh(); }
    }

    /// <summary>Shows the provider tile (off for the compact account switcher).</summary>
    public bool ShowsProvider
    {
        get => _showsProvider;
        set { _showsProvider = value; Refresh(); }
    }

    /// <summary>The account name the initials come from.</summary>
    public string? DisplayName
    {
        get => _displayName;
        set { _displayName = value; Refresh(); }
    }

    public IAccountIconInfo? Account
    {
        get => _account;
        set { _account = value; Refresh(); }
    }

    /// <summary>The shared provider glyph rule (Presentation.Core).</summary>
    public static global::s00pro.Core.Domain.Enums.s00proIconGlyph ProviderGlyph(AccountIconProvider provider, bool isTinted)
        => s00proAccountIconGlyphs.ProviderGlyph(provider, isTinted);

    private void Refresh()
    {
        if (_picture is null || _badge is null || Context is not { } context) return;
        _picture.Size = _sizeDp;
        var color = s00proColors.FromHexString(_account?.AccountColorHex);
        _picture.SetIdentity(_displayName, _displayName, color);
        _picture.Image = _isProfilePictureEnabled ? LoadPicture(_account?.ProfilePicturePath) : null;

        double badge = Math.Round(_sizeDp * 0.45);
        _badge.Visibility = _showsProvider && _account is not null ? ViewStates.Visible : ViewStates.Gone;
        if (_account is { } account) _badge.Icon = ProviderGlyph(account.Provider, false);
        _badge.GlyphSize = badge * 0.66;
        int badgePx = s00proUnits.Dp(context, badge);
        int overhang = s00proUnits.Dp(context, 3);
        _badge.LayoutParameters = new LayoutParams(badgePx, badgePx, GravityFlags.End | GravityFlags.Bottom)
        {
            RightMargin = -overhang,
            BottomMargin = -overhang
        };
    }

    /// <summary>Decodes a profile picture once per path; a missing or unreadable file shows the initials.</summary>
    private static Bitmap? LoadPicture(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        lock (Pictures)
        {
            if (Pictures.TryGetValue(path, out var cached)) return cached;
            Bitmap? bitmap = File.Exists(path) ? BitmapFactory.DecodeFile(path) : null;
            if (Pictures.Count > 64) Pictures.Clear();
            Pictures[path] = bitmap;
            return bitmap;
        }
    }
}
