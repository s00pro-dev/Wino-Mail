using System.ComponentModel;
using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Views;
using Android.Widget;
using Google.Android.Material.AppBar;
using Google.Android.Material.Button;
using Google.Android.Material.Chip;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Presentation;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Android.Views.Shell;
using s00pro.Mail.Controls.Android.Common;
using s00pro.Mail.ViewModels;
using s00pro.Mail.ViewModels.Data;
using s00pro.Presentation.Android;
using s00pro.Presentation.Bindings;

namespace s00pro.Mail.Android.Views.Contacts;

/// <summary>
/// The contact card (Windows ContactsPage detail pane; Mac and iOS contact cards; tablet board ContactsTablet) over the
/// shared <see cref="ContactsPageViewModel.SelectedContact"/>. Not a routed page: <see cref="ContactsFragment"/> places it
/// through <see cref="AndroidNavigationService.ShowDetailAsync"/>, so it covers the shell on compact widths (with Back)
/// and sits in the reader pane otherwise. It shows the picture, name, job, source and category chips, Send mail and Edit,
/// the Windows field sections (Email, Phone, Address, Personal; empty ones left out), Remove from this list on a list
/// filter, and Edit, Favourite and Delete in the top app bar. It closes when the selection empties.
/// </summary>
public sealed class ContactCardFragment : s00proFragment
{
    private const int MenuEdit = 1;
    private const int MenuFavorite = 2;
    private const int MenuDelete = 3;

    private readonly Dictionary<Guid, Bitmap?> _pictures = new();
    private ContactsPageViewModel? _viewModel;
    private AndroidNavigationService? _navigation;
    private IPictureStorageService? _pictureStorage;
    private AccountContactViewModel? _contact;
    private MaterialToolbar? _toolbar;
    private bool _compact;

    protected override int LayoutResource => Resource.Layout.fragment_contact_card;

    protected override void OnBind(View view)
    {
        var services = MainApplication.Services ?? throw new InvalidOperationException("The application services are not ready.");
        if (Entry is not { } entry) return;
        var context = view.RequireContext();
        _viewModel = services.GetRequiredService<ContactsPageViewModel>();
        _navigation = services.GetService<AndroidNavigationService>();
        _pictureStorage = services.GetService<IPictureStorageService>();
        _compact = services.GetRequiredService<IWindowSizeClassService>().WidthClass == WindowWidthClass.Compact;
        var dispatcher = entry.Dispatcher;

        if (view.FindViewById(Resource.Id.contact_card_content)?.Parent is s00proMaxWidthLayout column)
            column.MaxWidthDp = s00proTokens.Dp(context, Resource.Dimension.s00pro_people_card_max_width);
        if (view.FindViewById<s00proContactPicture>(Resource.Id.contact_card_avatar) is { } avatar)
            avatar.Size = s00proTokens.Dp(context, Resource.Dimension.s00pro_people_card_avatar);

        BuildToolbar(view, context);
        if (view.FindViewById<MaterialButton>(Resource.Id.contact_card_send) is { } send)
        {
            send.Text = Translator.ContactAction_SendMail;
            send.Icon = s00proIcons.Drawable(context, s00proIconGlyph.Mail, s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_glyph_small), s00proColors.AccentText(context));
            send.Click += (_, _) => { if (_contact is { } contact && _viewModel.ComposeToContactCommand.CanExecute(contact)) _viewModel.ComposeToContactCommand.Execute(contact); };
        }
        if (view.FindViewById<MaterialButton>(Resource.Id.contact_card_edit) is { } edit)
        {
            edit.Text = Translator.Buttons_Edit;
            edit.Icon = s00proIcons.Drawable(context, s00proIconGlyph.Edit, s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_glyph_small), s00proColors.AccentText(context));
            s00proMaterialAccent.Tint(edit, filled: false);
            edit.Click += (_, _) => Edit();
        }
        if (view.FindViewById<MaterialButton>(Resource.Id.contact_card_remove_from_list) is { } remove)
        {
            remove.Text = Translator.ContactAction_RemoveFromList;
            s00proMaterialAccent.Tint(remove, filled: false);
            remove.Click += (_, _) => { if (_contact is { } contact) PeopleViews.Observe(_viewModel.RemoveFromCurrentListCommand.ExecuteAsync(contact), ReportError); };
        }

        Bindings.Own(new PropertyBinding<ContactsPageViewModel, AccountContactViewModel?>(_viewModel, nameof(ContactsPageViewModel.SelectedContact),
            static vm => vm.SelectedContact, Show, dispatcher, ReportError));
        Bindings.Own(new PropertyBinding<ContactsPageViewModel, bool>(_viewModel, nameof(ContactsPageViewModel.SelectedFilter),
            static vm => vm.SelectedFilter?.IsList == true, _ => { if (_contact is { } contact) Apply(contact); }, dispatcher, ReportError));
        Bindings.Own(new ActionDisposable(() => Follow(null)));
    }

    private void BuildToolbar(View view, Context context)
    {
        _toolbar = view.FindViewById<MaterialToolbar>(Resource.Id.contact_card_toolbar);
        if (_toolbar is null) return;
        if (_compact)
        {
            // Full screen over the shell: pad clear of the status bar and offer Back.
            s00proInsets.Apply(view.FindViewById(Resource.Id.contact_card_root) ?? view, top: true, bottom: true);
            _toolbar.SetNavigationIcon(Resource.Drawable.s00pro_ic_arrow_back);
            _toolbar.NavigationContentDescription = Translator.Buttons_Back;
            _toolbar.NavigationClick += (_, _) => Activity?.OnBackPressedDispatcher.OnBackPressed();
        }
        double glyph = s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_glyph);
        var menu = _toolbar.Menu;
        menu.Clear();
        menu.Add(0, MenuEdit, 0, Translator.ContactAction_Edit)?.SetIcon(s00proIcons.Drawable(context, s00proIconGlyph.Edit, glyph, s00proColors.SecondaryText(context)))?.SetShowAsAction(ShowAsAction.IfRoom);
        menu.Add(0, MenuFavorite, 1, Translator.ContactAction_Favorite)?.SetShowAsAction(ShowAsAction.IfRoom);
        menu.Add(0, MenuDelete, 2, Translator.ContactAction_Delete)?.SetIcon(s00proIcons.Drawable(context, s00proIconGlyph.Delete, glyph, s00proColors.SecondaryText(context)))?.SetShowAsAction(ShowAsAction.IfRoom);
        _toolbar.MenuItemClick += (_, args) =>
        {
            if (_contact is not { } contact || _viewModel is not { } viewModel) return;
            switch (args.Item?.ItemId)
            {
                case MenuEdit: Edit(); break;
                case MenuFavorite: PeopleViews.Observe(viewModel.ToggleFavoriteCommand.ExecuteAsync(contact), ReportError); break;
                case MenuDelete: PeopleViews.Observe(viewModel.DeleteContactCommand.ExecuteAsync(contact), ReportError); break;
            }
        };
    }

    private void Edit()
    {
        if (_contact is { } contact && _viewModel is { } viewModel && contact.IsEditable && viewModel.EditContactCommand.CanExecute(contact))
            viewModel.EditContactCommand.Execute(contact);
    }

    private void Show(AccountContactViewModel? contact)
    {
        if (View is null) return;
        Follow(contact);
        if (contact is null)
        {
            // Deleted or cleared: the card leaves its host.
            if (_navigation is { CurrentDetailKey: ContactsFragment.CardKey } navigation) PeopleViews.Observe(navigation.CloseRenderingFrameAsync(), ReportError);
            return;
        }
        Apply(contact);
    }

    private void Follow(AccountContactViewModel? contact)
    {
        if (_contact is not null) _contact.PropertyChanged -= ContactChanged;
        _contact = contact;
        if (contact is not null) contact.PropertyChanged += ContactChanged;
    }

    private void ContactChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName is not (null or "" or nameof(AccountContactViewModel.IsFavorite) or nameof(AccountContactViewModel.SourceContact)
            or nameof(AccountContactViewModel.Categories) or nameof(AccountContactViewModel.Name) or nameof(AccountContactViewModel.ContactPictureFileId))) return;
        if (Entry is { } entry) _ = entry.Dispatcher.ExecuteOnUIThread(() => { if (View is not null && _contact is { } current) Apply(current); });
    }

    private void Apply(AccountContactViewModel contact)
    {
        if (View is not { } view || _viewModel is not { } viewModel) return;
        var context = view.RequireContext();
        var source = contact.SourceContact;
        if (_toolbar is not null)
        {
            _toolbar.Title = _compact ? string.Empty : contact.Name;
            if (_toolbar.Menu.FindItem(MenuFavorite) is { } favorite)
            {
                favorite.SetTitle(contact.FavoriteActionText);
                favorite.SetIcon(s00proIcons.Drawable(context, contact.IsFavorite ? s00proIconGlyph.StarFilled : s00proIconGlyph.Star, s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_glyph),
                    contact.IsFavorite ? s00proColors.Caution(context) : s00proColors.SecondaryText(context)));
            }
            _toolbar.Menu.FindItem(MenuEdit)?.SetVisible(contact.IsEditable);
            _toolbar.Menu.FindItem(MenuDelete)?.SetVisible(contact.CanDelete);
        }
        if (view.FindViewById<s00proContactPicture>(Resource.Id.contact_card_avatar) is { } avatar)
        {
            avatar.SetIdentity(contact.Name, contact.Address ?? contact.Name);
            avatar.Image = PeopleViews.LoadPicture(_pictureStorage, _pictures, contact.ContactPictureFileId, ReportError);
        }
        SetText(view, Resource.Id.contact_card_name, contact.Name);
        SetText(view, Resource.Id.contact_card_job, contact.JobTitleOrCompany);
        SetText(view, Resource.Id.contact_card_source, contact.SourceLabel);
        if (view.FindViewById<ChipGroup>(Resource.Id.contact_card_chips) is { } chips)
        {
            chips.RemoveAllViews();
            foreach (var category in contact.Categories)
            {
                var chip = s00proChips.Pill(context, category.Name ?? string.Empty, s00proIconGlyph.Tag);
                if (s00proColors.FromHexString(category.BackgroundColorHex) is { } fill)
                {
                    chip.ChipBackgroundColor = global::Android.Content.Res.ColorStateList.ValueOf(fill);
                    chip.SetTextColor(s00proColors.FromHexString(category.TextColorHex) ?? s00proColors.ReadableText(fill));
                    chip.ChipIcon = null;
                }
                chips.AddView(chip);
            }
            chips.Visibility = contact.HasCategories ? ViewStates.Visible : ViewStates.Gone;
        }
        if (view.FindViewById<MaterialButton>(Resource.Id.contact_card_send) is { } send) send.Enabled = viewModel.ComposeToContactCommand.CanExecute(contact);
        if (view.FindViewById<MaterialButton>(Resource.Id.contact_card_edit) is { } edit) edit.Visibility = contact.IsEditable ? ViewStates.Visible : ViewStates.Gone;
        if (view.FindViewById<MaterialButton>(Resource.Id.contact_card_remove_from_list) is { } remove)
            remove.Visibility = viewModel.SelectedFilter?.IsList == true ? ViewStates.Visible : ViewStates.Gone;
        if (view.FindViewById<LinearLayout>(Resource.Id.contact_card_sections) is { } sections) ApplySections(context, sections, source);
    }

    private static void SetText(View view, int id, string? text)
    {
        if (view.FindViewById<TextView>(id) is not { } label) return;
        label.Text = text ?? string.Empty;
        label.Visibility = string.IsNullOrWhiteSpace(text) ? ViewStates.Gone : ViewStates.Visible;
    }

    /// <summary>The Windows field sections in their order; an empty section is left out (Mac rule).</summary>
    private void ApplySections(Context context, LinearLayout host, AccountContact source)
    {
        host.RemoveAllViews();
        AddSection(context, host, Translator.ContactDetail_Email, source.EmailAddresses.OrderByDescending(item => item.IsPrimary).ThenBy(item => item.Order)
            .Select(item => (s00proIconGlyph.Mail, item.Address, item.Label, (Action?)(() => Compose(item.Address)))));
        AddSection(context, host, Translator.ContactDetail_Phone, source.PhoneNumbers.OrderByDescending(item => item.IsPrimary).ThenBy(item => item.Order)
            .Select(item => (s00proIconGlyph.Phone, item.Number, item.Kind.ToString(), (Action?)null)));
        AddSection(context, host, Translator.ContactDetail_Address, source.PostalAddresses
            .Select(item => (s00proIconGlyph.Location, ContactDisplayFormatter.FormatPostalAddress(item), item.Kind.ToString(), (Action?)null)));
        AddSection(context, host, Translator.ContactDetail_Personal,
        [
            (s00proIconGlyph.CalendarToday, ContactDisplayFormatter.FormatBirthday(source.BirthdayYear, source.BirthdayMonth, source.BirthdayDay), Translator.ContactDetail_Birthday, null),
            (s00proIconGlyph.Globe, source.Website, Translator.ContactDetail_Website, null),
            (s00proIconGlyph.Note, source.Notes, Translator.ContactDetail_Notes, null)
        ]);
    }

    private void Compose(string? address)
    {
        if (string.IsNullOrWhiteSpace(address) || _contact is not { } contact || _viewModel is not { } viewModel) return;
        if (viewModel.ComposeToContactCommand.CanExecute(contact)) viewModel.ComposeToContactCommand.Execute(contact);
    }

    private static void AddSection(Context context, LinearLayout host, string title, IEnumerable<(s00proIconGlyph Glyph, string? Value, string? Label, Action? Run)> items)
    {
        var rows = items.Where(item => !string.IsNullOrWhiteSpace(item.Value)).ToList();
        if (rows.Count == 0) return;
        var header = s00proTokens.Style(new TextView(context) { Text = title }, s00proTextStyle.Subheader);
        header.SetTextColor(s00proColors.AccentText(context));
        header.Gravity = GravityFlags.CenterVertical;
        header.SetMinHeight(s00proTokens.Px(context, Resource.Dimension.s00pro_m3_subheader_height));
        s00proTokens.Pad(header, Resource.Dimension.s00pro_people_card_padding, Resource.Dimension.s00pro_space_s, Resource.Dimension.s00pro_people_card_padding, 0);
        AndroidX.Core.View.ViewCompat.SetAccessibilityHeading(header, true);
        host.AddView(header, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        foreach (var (glyph, value, label, run) in rows) host.AddView(Item(context, glyph, value ?? string.Empty, label, run));
    }

    /// <summary>A Material 3 list item: the glyph in a 56 dp leading column, the value (body-large) over its label.</summary>
    private static View Item(Context context, s00proIconGlyph glyph, string value, string? label, Action? run)
    {
        var row = new LinearLayout(context) { Orientation = Orientation.Horizontal };
        row.SetGravity(GravityFlags.CenterVertical);
        row.SetMinimumHeight(s00proTokens.Px(context, Resource.Dimension.s00pro_people_item_min_height));
        s00proTokens.Pad(row, Resource.Dimension.s00pro_people_card_padding, Resource.Dimension.s00pro_space_s, Resource.Dimension.s00pro_people_card_padding, Resource.Dimension.s00pro_space_s);
        var icon = new s00proIconView(context) { Icon = glyph, GlyphSize = s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_glyph) };
        row.AddView(icon, new LinearLayout.LayoutParams(s00proTokens.Px(context, Resource.Dimension.s00pro_people_item_leading) - s00proTokens.Px(context, Resource.Dimension.s00pro_people_card_padding),
            ViewGroup.LayoutParams.WrapContent));
        var text = new LinearLayout(context) { Orientation = Orientation.Vertical };
        var primary = s00proTokens.Style(new TextView(context) { Text = value }, s00proTextStyle.ItemTitle);
        primary.SetTextIsSelectable(run is null);
        text.AddView(primary);
        if (!string.IsNullOrWhiteSpace(label))
        {
            var secondary = s00proTokens.Style(new TextView(context) { Text = label }, s00proTextStyle.ItemSupporting);
            secondary.SetMaxLines(1);
            secondary.Ellipsize = TextUtils.TruncateAt.End;
            text.AddView(secondary);
        }
        row.AddView(text, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
        if (run is not null)
        {
            row.Clickable = true;
            row.Focusable = true;
            row.Background = AndroidX.Core.Content.ContextCompat.GetDrawable(context, ShellViews.Ripple(context));
            row.Click += (_, _) => run();
        }
        row.LayoutParameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
        return row;
    }
}
