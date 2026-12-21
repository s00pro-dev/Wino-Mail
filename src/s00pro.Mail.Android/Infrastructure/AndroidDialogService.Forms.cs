using System.Collections.ObjectModel;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Core.Domain.Models.MailItem;
using s00pro.Core.Domain.Models.Synchronization;
using s00pro.Mail.Android.Views.Dialogs;
using s00pro.Mail.Controls.Android.Common;
using s00pro.Messaging.Server;
using s00pro.Messaging.UI;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Infrastructure;

/// <summary>
/// The form dialogs (the iOS UIKitDialogService.AliasCategory, Folders, Signature and AccountReorder partials; the Windows
/// ContentDialogs): Material dialogs built with <see cref="AndroidFormDialog{T}"/>, Cancel and a consequence-led primary
/// button, the Windows field order and an inline error.
/// </summary>
public sealed partial class AndroidDialogService
{
    /// <summary>A form dialog in the presentation gate; <paramref name="cancelled"/> when it is dismissed.</summary>
    private Task<T> FormAsync<T>(Func<AppCompatActivity, AndroidFormDialog<T>> build, T cancelled)
        => PresentAsync<T>((activity, completion) => build(activity).Build(completion), cancelled);

    /// <summary>
    /// Windows CreateAccountAliasDialog: alias address, then reply-to address. Always returns a dialog result whose alias is
    /// null when the person cancels, which is what the alias page checks.
    /// </summary>
    public async Task<ICreateAccountAliasDialog> ShowCreateAccountAliasDialogAsync()
    {
        var alias = await FormAsync<MailAccountAlias?>(activity =>
        {
            var form = new AndroidFormDialog<MailAccountAlias?>(activity, Translator.CreateAccountAliasDialog_Title, Translator.CreateAccountAliasDialog_Description, Translator.Buttons_Create);
            var address = form.AddTextField(Translator.CreateAccountAliasDialog_AliasAddress, email: true, helper: Translator.CreateAccountAliasDialog_AliasAddressPlaceholder);
            var replyTo = form.AddTextField(Translator.CreateAccountAliasDialog_ReplyToAddress, email: true, helper: Translator.CreateAccountAliasDialog_ReplyToAddressPlaceholder);
            form.CanConfirm = () => !string.IsNullOrWhiteSpace(address.Text);
            form.Primary = () =>
            {
                form.Finish(new MailAccountAlias
                {
                    AliasAddress = (address.Text ?? string.Empty).Trim(),
                    ReplyToAddress = (replyTo.Text ?? string.Empty).Trim(),
                    Id = Guid.NewGuid(),
                    IsPrimary = false,
                    IsVerified = false,
                    Source = AliasSource.Manual,
                    SendCapability = AliasSendCapability.Unknown
                });
                return Task.CompletedTask;
            };
            return form;
        }, null);
        return new AliasDialogResult { CreatedAccountAlias = alias };
    }

    /// <summary>Windows EditMailCategoryDialog: name, then one of the shared palette colours with a live chip; null when cancelled.</summary>
    public Task<MailCategoryDialogResult?> ShowEditMailCategoryDialogAsync(MailCategory? category = null) => FormAsync<MailCategoryDialogResult?>(activity =>
    {
        var palette = MailCategoryPalette.DefaultOptions;
        var selected = palette.FirstOrDefault(option =>
            string.Equals(option.BackgroundColorHex, category?.BackgroundColorHex, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(option.TextColorHex, category?.TextColorHex, StringComparison.OrdinalIgnoreCase)) ?? palette[0];

        var form = new AndroidFormDialog<MailCategoryDialogResult?>(activity,
            category is null ? Translator.MailCategoryDialog_CreateTitle : Translator.MailCategoryDialog_EditTitle, null, Translator.Buttons_Save);
        var name = form.AddTextField(Translator.MailCategoryDialog_Name, category?.Name, helper: Translator.MailCategoryDialog_NamePlaceholder);
        form.AddText(Translator.MailCategoryDialog_Color);
        var swatches = new SwatchGrid(activity, palette.Select(option => option.BackgroundColorHex).ToList()) { SelectedHex = selected.BackgroundColorHex, ContentDescription = Translator.MailCategoryDialog_Color };
        form.Add(swatches, Resource.Dimension.s00pro_space_2xs);

        // A live chip shows the name in the chosen pair, since the text colour is part of the choice.
        var chip = s00proTokens.Style(new TextView(activity), s00proTextStyle.BodyStrong);
        chip.SetPadding(s00proTokens.Px(activity, Resource.Dimension.s00pro_space_m), s00proTokens.Px(activity, Resource.Dimension.s00pro_space_2xs), s00proTokens.Px(activity, Resource.Dimension.s00pro_space_m), s00proTokens.Px(activity, Resource.Dimension.s00pro_space_2xs));
        var chipBackground = new GradientDrawable();
        chipBackground.SetCornerRadius(s00proTokens.PxF(activity, Resource.Dimension.s00pro_radius_small));
        chip.Background = chipBackground;
        var chipRow = new LinearLayout(activity);
        chipRow.AddView(chip);
        form.Add(chipRow);

        void UpdatePreview()
        {
            var fill = s00proColors.FromHexString(selected.BackgroundColorHex) ?? s00proColors.SubtleFill(activity);
            var text = s00proColors.FromHexString(selected.TextColorHex) ?? s00proColors.PrimaryText(activity);
            chipBackground.SetColor(fill);
            chipBackground.SetStroke(s00proTokens.Px(activity, Resource.Dimension.s00pro_stroke_hairline), text);
            chip.SetTextColor(text);
            chip.Text = string.IsNullOrWhiteSpace(name.Text) ? Translator.MailCategoryDialog_NamePlaceholder : name.Text.Trim();
        }

        swatches.Picked += (_, hex) =>
        {
            selected = palette.FirstOrDefault(option => option.BackgroundColorHex == hex) ?? selected;
            UpdatePreview();
        };
        name.TextChanged += (_, _) => UpdatePreview();
        form.CanConfirm = () => !string.IsNullOrWhiteSpace(name.Text);
        form.Primary = () =>
        {
            form.Finish(new MailCategoryDialogResult((name.Text ?? string.Empty).Trim(), selected.BackgroundColorHex, selected.TextColorHex));
            return Task.CompletedTask;
        };
        UpdatePreview();
        return form;
    }, null);

    /// <summary>Windows RenameFolderDialog: the server folder name and the local-only display name; null when cancelled.</summary>
    public Task<FolderRenameDialogResult?> ShowRenameFolderDialogAsync(string folderName, string? displayName, bool canRenameOnServer) => FormAsync<FolderRenameDialogResult?>(activity =>
    {
        var form = new AndroidFormDialog<FolderRenameDialogResult?>(activity, Translator.DialogMessage_RenameFolderTitle, null, Translator.FolderOperation_Rename);
        var name = form.AddTextField(Translator.RenameFolderDialog_FolderNameHeader, folderName, helper: canRenameOnServer ? Translator.RenameFolderDialog_FolderNameDescription : Translator.RenameFolderDialog_SystemFolderNameDescription);
        name.Enabled = canRenameOnServer;
        var display = form.AddTextField(Translator.RenameFolderDialog_DisplayNameHeader, displayName, helper: Translator.RenameFolderDialog_DisplayNameDescription);
        form.CanConfirm = () => !string.IsNullOrWhiteSpace(name.Text);
        form.Primary = () =>
        {
            form.Finish(new FolderRenameDialogResult((name.Text ?? string.Empty).Trim(), (display.Text ?? string.Empty).Trim()));
            return Task.CompletedTask;
        };
        return form;
    }, null);

    /// <summary>
    /// Windows SystemFolderConfigurationDialog plus the DialogService post-flow: save the configuration, show the success
    /// message, announce the folder change and request a full folder synchronization.
    /// </summary>
    public async Task HandleSystemFolderConfigurationDialogAsync(Guid accountId, IFolderService folderService)
    {
        try
        {
            var folders = await folderService.GetFoldersAsync(accountId) ?? [];
            var configuration = await FormAsync<SystemFolderConfiguration?>(activity => SystemFolderForm(activity, folders), null);
            if (configuration is null) return;

            await folderService.UpdateSystemFolderConfigurationAsync(accountId, configuration);
            InfoBarMessage(Translator.SystemFolderConfigSetupSuccess_Title, Translator.SystemFolderConfigSetupSuccess_Message, InfoBarMessageType.Success);
            WeakReferenceMessenger.Default.Send(new AccountFolderConfigurationUpdated(accountId));
            WeakReferenceMessenger.Default.Send(new NewMailSynchronizationRequested(new MailSynchronizationOptions
            {
                AccountId = accountId,
                Type = MailSynchronizationType.FullFolders,
            }));
        }
        catch (Exception exception)
        {
            InfoBarMessage(Translator.Error_FailedToSetupSystemFolders_Title, exception.Message, InfoBarMessageType.Error);
        }
    }

    /// <summary>One dropdown per special folder (Sent, Draft, Archive, Trash, Junk), prefilled; the Windows validation.</summary>
    private static AndroidFormDialog<SystemFolderConfiguration?> SystemFolderForm(Context context, List<MailItemFolder> folders)
    {
        var description = $"{Translator.SystemFolderConfigDialog_MessageFirstLine}\n{Translator.SystemFolderConfigDialog_MessageSecondLine}";
        var form = new AndroidFormDialog<SystemFolderConfiguration?>(context, Translator.SettingsConfigureSpecialFolders_Title, description, Translator.Buttons_SaveConfiguration);
        // The first entry is "no folder", like the empty Windows ComboBox.
        var names = new List<string> { "—" };
        names.AddRange(folders.Select(folder => folder.ResolvedDisplayName ?? string.Empty));

        FormPopUp Picker(string header, SpecialFolderType type)
            => form.AddPopUp(header, names, folders.FindIndex(folder => folder.SpecialFolderType == type) + 1);

        var sent = Picker(Translator.SystemFolderConfigDialog_SentFolderHeader, SpecialFolderType.Sent);
        var draft = Picker(Translator.SystemFolderConfigDialog_DraftFolderHeader, SpecialFolderType.Draft);
        var archive = Picker(Translator.SystemFolderConfigDialog_ArchiveFolderHeader, SpecialFolderType.Archive);
        var trash = Picker(Translator.SystemFolderConfigDialog_DeletedFolderHeader, SpecialFolderType.Deleted);
        var junk = Picker(Translator.SystemFolderConfigDialog_JunkFolderHeader, SpecialFolderType.Junk);

        MailItemFolder? Selected(FormPopUp popup)
        {
            var index = popup.SelectedIndex - 1;
            return index >= 0 && index < folders.Count ? folders[index] : null;
        }

        form.Primary = () =>
        {
            // Same order and rules as Windows: Sent, Draft, Archive, Trash, Junk.
            var chosen = new[] { Selected(sent), Selected(draft), Selected(archive), Selected(trash), Selected(junk) }.OfType<MailItemFolder>().ToList();
            if (chosen.Select(folder => folder.Id).Distinct().Count() != chosen.Count) form.ShowError(Translator.SystemFolderConfigDialogValidation_DuplicateSystemFolders);
            else if (chosen.Any(folder => folder.SpecialFolderType == SpecialFolderType.Inbox)) form.ShowError(Translator.SystemFolderConfigDialogValidation_InboxSelected);
            // An unset slot is passed as null, as the Windows dialog does; the folder service skips it.
            else form.Finish(new SystemFolderConfiguration(Selected(sent), Selected(draft), Selected(archive), Selected(trash), Selected(junk)));
            return Task.CompletedTask;
        };
        return form;
    }

    /// <summary>
    /// Windows SignatureEditorDialog: the name, then the rich text editor. Same contract as Windows, the Mac and iOS: null
    /// when cancelled; a new signature gets a new Id and no account id, an edited one keeps its Id and MailAccountId.
    /// </summary>
    public async Task<AccountSignature?> ShowSignatureEditorDialog(AccountSignature? signatureModel = null)
    {
        var accountLine = await AccountLineAsync(signatureModel?.MailAccountId);
        var saved = await FormAsync<(string Name, string Html)?>(activity =>
        {
            var form = new AndroidFormDialog<(string Name, string Html)?>(activity,
                signatureModel is null ? Translator.SignatureEditorDialog_Title : signatureModel.Name ?? Translator.SignatureEditorDialog_Title,
                accountLine, Translator.Buttons_Save);
            var name = form.AddTextField(Translator.SignatureEditorDialog_SignatureName_TitleNew, signatureModel?.Name);
            var editor = form.Add(new s00proHtmlTextEditor(activity, Translator.SignatureEditorDialog_Title, Resource.Dimension.s00pro_editor_compact_min_height));
            editor.Html = signatureModel?.HtmlBody ?? string.Empty;
            form.CanConfirm = () => !string.IsNullOrWhiteSpace(name.Text);
            form.Primary = () =>
            {
                form.Finish(((name.Text ?? string.Empty).Trim(), editor.Html));
                return Task.CompletedTask;
            };
            return form;
        }, null);
        if (saved is not { } result) return null;
        if (signatureModel is null)
            return new AccountSignature { Id = Guid.NewGuid(), Name = result.Name, HtmlBody = result.Html };
        return new AccountSignature { Id = signatureModel.Id, Name = result.Name, MailAccountId = signatureModel.MailAccountId, HtmlBody = result.Html };
    }

    /// <summary>"Account name · address" under the signature title, when the signature's account is known.</summary>
    private async Task<string?> AccountLineAsync(Guid? accountId)
    {
        if (accountId is not { } id || id == Guid.Empty || services.GetService<IAccountService>() is not { } accounts) return null;
        try
        {
            var account = await accounts.GetAccountAsync(id);
            if (account is null) return null;
            return string.IsNullOrWhiteSpace(account.Address) || account.Address == account.Name ? account.Name : $"{account.Name} · {account.Address}";
        }
        catch (Exception exception)
        {
            Serilog.Log.Warning(exception, "Could not read the signature's account.");
            return null;
        }
    }

    /// <summary>
    /// Windows AccountReorderDialog: the accounts with Move up and Move down per row (TalkBack reachable; Android has no
    /// always-on reorder handles). Save stores the order the way Windows, the Mac and iOS do (start-up entity id to index)
    /// and mirrors it in the bound collection; Cancel changes nothing.
    /// </summary>
    public async Task ShowAccountReorderDialogAsync(ObservableCollection<IAccountProviderDetailViewModel> availableAccounts)
    {
        var accounts = (availableAccounts ?? []).ToList();
        var order = await FormAsync<List<IAccountProviderDetailViewModel>?>(activity =>
        {
            var form = new AndroidFormDialog<List<IAccountProviderDetailViewModel>?>(activity, Translator.SettingsReorderAccounts_Title,
                Translator.SettingsReorderAccounts_Description, Translator.Buttons_Save);
            var working = accounts.ToList();
            var list = form.Add(new LinearLayout(activity) { Orientation = Orientation.Vertical });
            void Render()
            {
                list.RemoveAllViews();
                for (int index = 0; index < working.Count; index++)
                {
                    int position = index;
                    var account = working[index];
                    var row = new LinearLayout(activity) { Orientation = Orientation.Horizontal };
                    row.SetGravity(GravityFlags.CenterVertical);
                    row.SetMinimumHeight(s00proTokens.Px(activity, Resource.Dimension.s00pro_size_touch_large));
                    var title = s00proTokens.Style(new TextView(activity) { Text = account.StartupEntityTitle }, s00proTextStyle.Body);
                    title.SetMaxLines(1);
                    title.Ellipsize = global::Android.Text.TextUtils.TruncateAt.End;
                    row.AddView(title, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
                    row.AddView(MoveButton(activity, s00proIconGlyph.ChevronUp, $"{Translator.MailFilters_MoveUp}: {account.StartupEntityTitle}", position > 0, () =>
                    {
                        (working[position - 1], working[position]) = (working[position], working[position - 1]);
                        Render();
                    }));
                    row.AddView(MoveButton(activity, s00proIconGlyph.ChevronDown, $"{Translator.MailFilters_MoveDown}: {account.StartupEntityTitle}", position < working.Count - 1, () =>
                    {
                        (working[position + 1], working[position]) = (working[position], working[position + 1]);
                        Render();
                    }));
                    list.AddView(row);
                }
            }
            Render();
            form.Primary = async () =>
            {
                form.SetBusy(true);
                try
                {
                    if (services.GetService<IAccountService>() is { } service)
                        await service.UpdateAccountOrdersAsync(working.ToDictionary(account => account.StartupEntityId, account => working.IndexOf(account)));
                    form.Finish(working);
                }
                catch (Exception exception)
                {
                    form.SetBusy(false);
                    form.ShowError(exception.Message);
                }
            };
            return form;
        }, null);
        if (order is null || availableAccounts is null) return;
        // Mirror the new order in the bound collection so the settings page updates in place.
        await dispatcher.ExecuteOnUIThread(() =>
        {
            for (int index = 0; index < order.Count; index++)
            {
                var current = availableAccounts.IndexOf(order[index]);
                if (current >= 0 && current != index) availableAccounts.Move(current, index);
            }
        });
    }

    private static View MoveButton(Context context, s00proIconGlyph glyph, string label, bool enabled, Action move)
    {
        var button = new s00proIconView(context) { Icon = glyph, GlyphSize = s00proTokens.Dp(context, Resource.Dimension.s00pro_glyph_m), ContentDescription = label, Clickable = enabled, Focusable = enabled, Gravity = GravityFlags.Center, Enabled = enabled };
        button.SetTextColor(enabled ? s00proColors.PrimaryText(context) : s00proColors.TertiaryText(context));
        button.LayoutParameters = new LinearLayout.LayoutParams(s00proTokens.Px(context, Resource.Dimension.s00pro_size_touch), s00proTokens.Px(context, Resource.Dimension.s00pro_size_touch));
        if (enabled) button.Click += (_, _) => move();
        return button;
    }

    /// <summary>
    /// Keyboard shortcuts need a hardware keyboard handler, which Android does not have yet
    /// (<see cref="IPlatformCapabilities.KeyboardShortcuts"/> is false, so the Keyboard shortcuts page is not listed and
    /// nothing opens this). It answers like Cancel.
    /// </summary>
    public Task<KeyboardShortcutDialogResult> ShowKeyboardShortcutDialogAsync(KeyboardShortcut? existingShortcut = null)
    {
        Serilog.Log.Information("Keyboard shortcuts are not offered on Android (no hardware shortcut handling).");
        return Task.FromResult(KeyboardShortcutDialogResult.Canceled());
    }

    /// <summary>The alias dialog contract; the alias stays null when cancelled.</summary>
    private sealed class AliasDialogResult : ICreateAccountAliasDialog
    {
        public MailAccountAlias? CreatedAccountAlias { get; set; }
    }

    /// <summary>A wrapping grid of round colour swatches (iOS s00proColorSwatchPicker); the selected one carries a ring.</summary>
    private sealed class SwatchGrid : GridLayout
    {
        private readonly List<(string Hex, View View, GradientDrawable Ring)> _items = [];

        public SwatchGrid(Context context, IReadOnlyList<string> colors) : base(context)
        {
            ColumnCount = 7;
            int size = s00proTokens.Px(context, Resource.Dimension.s00pro_size_swatch_large);
            int gap = s00proTokens.Px(context, Resource.Dimension.s00pro_space_2xs);
            foreach (var hex in colors)
            {
                var fill = new GradientDrawable();
                fill.SetShape(ShapeType.Oval);
                fill.SetColor(s00proColors.FromHexString(hex) ?? s00proTokens.Color(context, Resource.Color.s00pro_swatch_fallback));
                fill.SetStroke(s00proTokens.Px(context, Resource.Dimension.s00pro_stroke_hairline), s00proColors.CardStroke(context));
                var ring = new GradientDrawable();
                ring.SetShape(ShapeType.Oval);
                ring.SetColor(Color.Transparent);
                var swatch = new View(context) { Background = fill, Foreground = ring, Clickable = true, Focusable = true, ContentDescription = hex };
                swatch.Click += (_, _) =>
                {
                    SelectedHex = hex;
                    Picked?.Invoke(this, hex);
                };
                var layout = new LayoutParams { Width = size, Height = size };
                layout.SetMargins(gap, gap, gap, gap);
                AddView(swatch, layout);
                _items.Add((hex, swatch, ring));
            }
        }

        public event EventHandler<string>? Picked;

        public string? SelectedHex
        {
            set
            {
                var context = this.RequireContext();
                foreach (var (hex, view, ring) in _items)
                {
                    bool selected = string.Equals(hex, value, StringComparison.OrdinalIgnoreCase);
                    ring.SetStroke(selected ? s00proTokens.Px(context, Resource.Dimension.s00pro_stroke_selection) : 0, s00proColors.PrimaryText(context));
                    view.Selected = selected;
                }
            }
        }
    }
}
