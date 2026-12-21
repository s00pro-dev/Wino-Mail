using Android.Graphics;
using AndroidX.RecyclerView.Widget;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Presentation;
using s00pro.Mail.Controls.Core;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.MailList;

/// <summary>
/// Swipe actions on mail rows through <see cref="ItemTouchHelper"/> (canvas Components: leading Archive, trailing
/// Delete, both configurable in Settings). The page decides which operation a swipe runs (the user's swipe preferences
/// and the ViewModel's rules, for example Unarchive in the archive folder) and runs it; the helper only draws the action
/// tile (shared <see cref="MailOperationDisplay"/> title and glyph) and reports the swipe. After a swipe the row slides
/// back; the ViewModel removes it when the operation moves it out of the folder.
/// </summary>
public sealed class s00proMailSwipeHelper : ItemTouchHelper.SimpleCallback
{
    private readonly s00proMailListAdapter _adapter;
    private readonly Func<MailListRow, bool, MailOperation?> _operation;
    private readonly Action<MailListRow, bool> _invoked;
    private readonly Paint _fill = new();
    private readonly Paint _glyph = new(PaintFlags.AntiAlias);
    private readonly Paint _label = new(PaintFlags.AntiAlias);

    /// <param name="operation">The operation for a row and side (true = leading, a start-to-end swipe); null disables that side.</param>
    /// <param name="invoked">Runs the swipe for the row and side (true = leading).</param>
    public s00proMailSwipeHelper(s00proMailListAdapter adapter, Func<MailListRow, bool, MailOperation?> operation, Action<MailListRow, bool> invoked)
        : base(0, ItemTouchHelper.Start | ItemTouchHelper.End)
    {
        _adapter = adapter;
        _operation = operation;
        _invoked = invoked;
        _glyph.TextAlign = Paint.Align.Center;
        _glyph.Color = Color.White;
        _label.TextAlign = Paint.Align.Center;
        _label.Color = Color.White;
        _label.SetTypeface(Typeface.Create("sans-serif-medium", TypefaceStyle.Normal));
    }

    /// <summary>Attaches a new helper to <paramref name="recyclerView"/>.</summary>
    public static ItemTouchHelper Attach(RecyclerView recyclerView, s00proMailListAdapter adapter,
        Func<MailListRow, bool, MailOperation?> operation, Action<MailListRow, bool> invoked)
    {
        var helper = new ItemTouchHelper(new s00proMailSwipeHelper(adapter, operation, invoked));
        helper.AttachToRecyclerView(recyclerView);
        return helper;
    }

    /// <summary>The tile colour for an operation: archive green, delete red, flag amber, read state accent.</summary>
    public static Color ActionColor(global::Android.Content.Context context, MailOperation operation) => operation switch
    {
        MailOperation.Archive or MailOperation.UnArchive => s00proColors.Success(context),
        MailOperation.SoftDelete or MailOperation.HardDelete or MailOperation.MoveToJunk => s00proColors.Critical(context),
        MailOperation.SetFlag or MailOperation.ClearFlag => s00proColors.Caution(context),
        MailOperation.MarkAsRead or MailOperation.MarkAsUnread => s00proColors.Accent(context),
        _ => s00proColors.SecondaryText(context)
    };

    public override bool OnMove(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder, RecyclerView.ViewHolder target) => false;

    public override int GetSwipeDirs(RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder)
    {
        if (_adapter.IsSelectionMode || _adapter.RowAt(viewHolder.BindingAdapterPosition) is not { } row) return 0;
        int directions = 0;
        // ItemTouchHelper END is a start-to-end swipe (rightward in left-to-right layouts): the leading action.
        if (_operation(row, true) is not null) directions |= ItemTouchHelper.End;
        if (_operation(row, false) is not null) directions |= ItemTouchHelper.Start;
        return directions;
    }

    public override void OnSwiped(RecyclerView.ViewHolder viewHolder, int direction)
    {
        int position = viewHolder.BindingAdapterPosition;
        if (_adapter.RowAt(position) is not { } row) return;
        bool leading = (direction & ItemTouchHelper.End) != 0;
        _adapter.NotifyItemChanged(position);
        if (_operation(row, leading) is not null) _invoked(row, leading);
    }

    public override void OnChildDraw(Canvas c, RecyclerView recyclerView, RecyclerView.ViewHolder viewHolder, float dX, float dY, int actionState, bool isCurrentlyActive)
    {
        var item = viewHolder.ItemView;
        if (actionState == ItemTouchHelper.ActionStateSwipe && dX != 0 && _adapter.RowAt(viewHolder.BindingAdapterPosition) is { } row
            && item.Context is { } context)
        {
            bool rightward = dX > 0;
            bool leading = item.LayoutDirection == global::Android.Views.LayoutDirection.Rtl ? !rightward : rightward;
            if (_operation(row, leading) is { } operation)
            {
                _fill.Color = ActionColor(context, operation);
                float left = rightward ? item.Left : item.Right + dX;
                float right = rightward ? item.Left + dX : item.Right;
                c.DrawRect(left, item.Top, right, item.Bottom, _fill);

                float tile = s00proUnits.DpF(context, 96);
                float centerX = rightward ? item.Left + tile / 2 : item.Right - tile / 2;
                float centerY = (item.Top + item.Bottom) / 2f;
                _glyph.SetTypeface(s00proIcons.Mono(context));
                _glyph.TextSize = s00proUnits.DpF(context, 22);
                _label.TextSize = s00proUnits.Sp(context, 11);
                c.Save();
                c.ClipRect(left, item.Top, right, item.Bottom);
                c.DrawText(s00proIcons.Glyph(MailOperationDisplay.GetGlyph(operation)), centerX, centerY - s00proUnits.DpF(context, 2), _glyph);
                c.DrawText(Title(operation), centerX, centerY + s00proUnits.DpF(context, 16), _label);
                c.Restore();
            }
        }
        base.OnChildDraw(c, recyclerView, viewHolder, dX, dY, actionState, isCurrentlyActive);
    }

    private static string Title(MailOperation operation)
        => operation == MailOperation.SetFlag ? global::s00pro.Core.Domain.Translator.MailOperation_Flag : MailOperationDisplay.GetTitle(operation);
}
