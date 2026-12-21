using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Util;
using Android.Widget;
using Google.Android.Material.Shape;

namespace s00pro.Presentation.Android;

/// <summary>
/// The s00pro zone (UIKit <c>s00proZoneView</c>): one rounded 10 dp surface over the wallpaper with a hairline stroke and a
/// small elevation, clipping its content to the rounded shape. The fill follows the custom theme's Workspace (or
/// ReadingPane, <see cref="Surface"/>) colour. Usable from XML as <c>com.s00promail.presentation.s00proZoneLayout</c>.
/// </summary>
[Register("com.s00promail.presentation.s00proZoneLayout")]
public class s00proZoneLayout : FrameLayout
{
    private readonly MaterialShapeDrawable _shape = new();
    private s00proThemeSurface _surface = s00proThemeSurface.Workspace;
    private double _radiusDp = 10;

    public s00proZoneLayout(Context context) : base(context) => Initialize();
    public s00proZoneLayout(Context context, IAttributeSet? attrs) : base(context, attrs) => Initialize();
    public s00proZoneLayout(Context context, IAttributeSet? attrs, int defStyleAttr) : base(context, attrs, defStyleAttr) => Initialize();
    protected s00proZoneLayout(IntPtr handle, JniHandleOwnership transfer) : base(handle, transfer) { }

    private void Initialize()
    {
        Background = _shape;
        ClipToOutline = true;
        Elevation = s00proUnits.DpF(this.RequireContext(), 2);
        Refresh();
    }

    /// <summary>Which custom theme surface recolours the zone: Workspace (default) or ReadingPane.</summary>
    public s00proThemeSurface Surface
    {
        get => _surface;
        set { _surface = value; Refresh(); }
    }

    /// <summary>Corner radius in dp (10 by default; 0 for a zone that fills a pane edge to edge).</summary>
    public double CornerRadiusDp
    {
        get => _radiusDp;
        set { _radiusDp = value; Refresh(); }
    }

    private bool _isPlain;

    /// <summary>
    /// A zone without its surface (no fill, stroke or elevation) whose children draw their own surfaces over the
    /// wallpaper, such as Settings pages where every card is its own surface.
    /// </summary>
    public bool IsPlain
    {
        get => _isPlain;
        set
        {
            if (_isPlain == value) return;
            _isPlain = value;
            Background = value ? null : _shape;
            ClipToOutline = !value;
            Elevation = value ? 0 : s00proUnits.DpF(this.RequireContext(), 2);
        }
    }

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        s00proThemeSurfaces.Changed += ThemeChanged;
        Refresh();
    }

    protected override void OnDetachedFromWindow()
    {
        s00proThemeSurfaces.Changed -= ThemeChanged;
        base.OnDetachedFromWindow();
    }

    private void ThemeChanged(object? sender, EventArgs args) => Refresh();

    private void Refresh()
    {
        if (Context is not { } context) return;
        bool dark = s00proColors.IsDark(context);
        var fill = s00proThemeSurfaces.Resolve(_surface, dark) ?? s00proColors.ZoneFill(context);
        _shape.ShapeAppearanceModel = ShapeAppearanceModel.InvokeBuilder().SetAllCornerSizes(s00proUnits.DpF(context, _radiusDp)).Build();
        _shape.FillColor = global::Android.Content.Res.ColorStateList.ValueOf(fill);
        _shape.SetStroke(s00proUnits.DpF(context, 1), s00proColors.ZoneStroke(context));
        Invalidate();
    }
}
