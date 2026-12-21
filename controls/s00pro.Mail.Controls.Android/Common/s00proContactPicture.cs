using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Util;
using Android.Views;
using s00pro.Mail.Controls.Core;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.Common;

/// <summary>
/// A round initials avatar or picture (UIKit <c>s00proContactPicture</c>): the picture centre-cropped into a circle, or
/// up to two initials on the stable s00pro palette colour of the address (shared <see cref="ContactPictureAppearance"/>).
/// Usable from XML as <c>com.s00promail.controls.s00proContactPicture</c>.
/// </summary>
[Register("com.s00promail.controls.s00proContactPicture")]
public class s00proContactPicture : View
{
    private readonly Paint _fill = new(PaintFlags.AntiAlias);
    private readonly Paint _text = new(PaintFlags.AntiAlias);
    private readonly Paint _image = new(PaintFlags.AntiAlias | PaintFlags.FilterBitmap);
    private readonly RectF _bounds = new();
    private double _sizeDp = 40;
    private bool _isSquare;
    private string _initials = "?";
    private Bitmap? _bitmap;
    private Color _color = s00proColors.AvatarColor(null);
    // The picture shader for the current bitmap and bounds, and the initials baseline offset for the current text size
    // (OnDraw runs on every frame the row is redrawn; new Java objects there churn both garbage collectors).
    private BitmapShader? _shader;
    private Bitmap? _shaderBitmap;
    private (float Width, float Height) _shaderView;
    private float _metricsTextSize = -1;
    private float _baselineOffset;

    public s00proContactPicture(Context context) : base(context) => Initialize();
    public s00proContactPicture(Context context, IAttributeSet? attrs) : base(context, attrs) => Initialize();
    protected s00proContactPicture(IntPtr handle, JniHandleOwnership transfer) : base(handle, transfer) { }

    private void Initialize()
    {
        _text.Color = Color.White;
        _text.TextAlign = Paint.Align.Center;
        _text.SetTypeface(Typeface.Create("sans-serif-medium", TypefaceStyle.Normal));
        ImportantForAccessibility = ImportantForAccessibility.No;
    }

    /// <summary>Diameter in dp.</summary>
    public double Size
    {
        get => _sizeDp;
        set
        {
            if (_sizeDp == value) return;
            _sizeDp = value;
            RequestLayout();
            Invalidate();
        }
    }

    /// <summary>Rounded square (4 dp corners) instead of a circle, for account and calendar pictures.</summary>
    public bool IsSquare
    {
        get => _isSquare;
        set { _isSquare = value; Invalidate(); }
    }

    /// <summary>Initials from <paramref name="displayName"/>, colour from <paramref name="colorKey"/> unless overridden.</summary>
    public void SetIdentity(string? displayName, string? colorKey, Color? colorOverride = null)
    {
        var initials = ContactPictureAppearance.Initials(displayName);
        var color = colorOverride ?? s00proColors.AvatarColor(colorKey);
        if (initials == _initials && color == _color) return;
        _initials = initials;
        _color = color;
        Invalidate();
    }

    /// <summary>The picture; null shows the initials.</summary>
    public Bitmap? Image
    {
        get => _bitmap;
        set
        {
            if (ReferenceEquals(_bitmap, value)) return;
            _bitmap = value;
            _image.SetShader(null);
            _shader = null;
            _shaderBitmap = null;
            Invalidate();
        }
    }

    public static string Initials(string? name) => ContactPictureAppearance.Initials(name);

    protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
    {
        int size = s00proUnits.Dp(this.RequireContext(), _sizeDp);
        SetMeasuredDimension(ResolveSize(size, widthMeasureSpec), ResolveSize(size, heightMeasureSpec));
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);
        float size = Math.Min(Width, Height);
        if (size <= 0) return;
        _bounds.Set((Width - size) / 2, (Height - size) / 2, (Width + size) / 2, (Height + size) / 2);
        float radius = _isSquare ? s00proUnits.DpF(this.RequireContext(), 4) : size / 2;

        if (_bitmap is { } bitmap && bitmap.Width > 0 && bitmap.Height > 0)
        {
            if (_shader is null || !ReferenceEquals(_shaderBitmap, bitmap) || _shaderView != (Width, Height))
            {
                var shader = new BitmapShader(bitmap, s00proGraphics.Clamp, s00proGraphics.Clamp);
                float scale = Math.Max(size / bitmap.Width, size / bitmap.Height);
                var matrix = new Matrix();
                matrix.SetScale(scale, scale);
                matrix.PostTranslate(_bounds.Left + (size - bitmap.Width * scale) / 2, _bounds.Top + (size - bitmap.Height * scale) / 2);
                shader.SetLocalMatrix(matrix);
                _image.SetShader(shader);
                _shader = shader;
                _shaderBitmap = bitmap;
                _shaderView = (Width, Height);
            }
            canvas.DrawRoundRect(_bounds, radius, radius, _image);
            return;
        }

        _fill.Color = _color;
        canvas.DrawRoundRect(_bounds, radius, radius, _fill);
        float textSize = size * 0.375f;
        if (textSize != _metricsTextSize)
        {
            _text.TextSize = textSize;
            var metrics = _text.GetFontMetrics();
            _baselineOffset = ((metrics?.Ascent ?? 0) + (metrics?.Descent ?? 0)) / 2;
            _metricsTextSize = textSize;
        }
        float baseline = _bounds.CenterY() - _baselineOffset;
        canvas.DrawText(_initials, _bounds.CenterX(), baseline, _text);
    }
}
