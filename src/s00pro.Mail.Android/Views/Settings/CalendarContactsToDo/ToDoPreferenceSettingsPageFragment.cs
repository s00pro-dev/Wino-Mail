using Android.Widget;
using Android.Views;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.ViewModels;
using s00pro.Mail.ViewModels.Data;

namespace s00pro.Mail.Android.Views.Settings.CalendarContactsToDo;

/// <summary>
/// To Do preferences: new task list, start view, completed tasks, sound and delete confirmation (Windows
/// ToDoPreferenceSettingsPage, iOS ToDoPreferenceSettingsPageViewController). Each pop-up pair stacks under the card
/// text; the second pop-up shows only when the first choice asks for it.
/// </summary>
public sealed class ToDoPreferenceSettingsPageFragment : SettingsPageFragment<ToDoPreferenceSettingsPageViewModel>
{
    protected override void BuildPage()
    {
        var vm = VM;
        var creationList = Bind.PopUp<ToDoPreferenceSettingsPageViewModel, TaskListPreferenceOption>(vm, s => s.TaskLists.ToList(), o => o.DisplayText,
            nameof(vm.SelectedCreationList), s => s.SelectedCreationList, (s, v) => s.SelectedCreationList = v, itemsCollection: vm.TaskLists);
        Bind.Visible(creationList, vm, nameof(vm.ShouldShowSpecificCreationList), s => s.ShouldShowSpecificCreationList);
        var startList = Bind.PopUp<ToDoPreferenceSettingsPageViewModel, TaskListPreferenceOption>(vm, s => s.TaskLists.ToList(), o => o.DisplayText,
            nameof(vm.SelectedStartList), s => s.SelectedStartList, (s, v) => s.SelectedStartList = v, itemsCollection: vm.TaskLists);
        Bind.Visible(startList, vm, nameof(vm.ShouldShowSpecificStartList), s => s.ShouldShowSpecificStartList);
        var hideDelay = Bind.PopUp<ToDoPreferenceSettingsPageViewModel, CompletedTaskHideDelayOption>(vm, s => s.CompletedTaskHideDelays.ToList(), o => o.DisplayText,
            nameof(vm.SelectedCompletedTaskHideDelay), s => s.SelectedCompletedTaskHideDelay, (s, v) => s.SelectedCompletedTaskHideDelay = v);
        Bind.Visible(hideDelay, vm, nameof(vm.ShouldShowHideDelay), s => s.ShouldShowHideDelay);

        AddGroup(null,
            StackedCard(Translator.ToDoSettings_NewTasks_Header, Translator.ToDoSettings_NewTasks_Description, s00proIconGlyph.Add,
                Pair(Bind.PopUp<ToDoPreferenceSettingsPageViewModel, DestinationBehaviorOption>(vm, s => s.DestinationBehaviors.ToList(), o => o.DisplayText,
                    nameof(vm.SelectedDestinationBehavior), s => s.SelectedDestinationBehavior, (s, v) => s.SelectedDestinationBehavior = v), creationList)),
            StackedCard(Translator.ToDoSettings_StartView_Header, Translator.ToDoSettings_StartView_Description, s00proIconGlyph.Home,
                Pair(Bind.PopUp<ToDoPreferenceSettingsPageViewModel, ToDoStartViewOption>(vm, s => s.StartViews.ToList(), o => o.DisplayText,
                    nameof(vm.SelectedStartView), s => s.SelectedStartView, (s, v) => s.SelectedStartView = v), startList)),
            StackedCard(Translator.ToDoSettings_Completed_Header, Translator.ToDoSettings_Completed_Description, s00proIconGlyph.Checkmark,
                Pair(Bind.PopUp<ToDoPreferenceSettingsPageViewModel, CompletedTaskTreatmentOption>(vm, s => s.CompletedTaskTreatments.ToList(), o => o.DisplayText,
                    nameof(vm.SelectedCompletedTaskTreatment), s => s.SelectedCompletedTaskTreatment, (s, v) => s.SelectedCompletedTaskTreatment = v), hideDelay)),
            Card(Translator.ToDoSettings_Sound_Header, Translator.ToDoSettings_Sound_Description, s00proIconGlyph.Speaker,
                Bind.Switch(vm, nameof(vm.IsTaskCompletionSoundEnabled), s => s.IsTaskCompletionSoundEnabled, (s, v) => s.IsTaskCompletionSoundEnabled = v, Translator.ToDoSettings_Sound_Header)),
            Card(Translator.ToDoSettings_DeleteConfirmation_Header, Translator.ToDoSettings_DeleteConfirmation_Description, s00proIconGlyph.Delete,
                Bind.Switch(vm, nameof(vm.IsTaskDeleteConfirmationEnabled), s => s.IsTaskDeleteConfirmationEnabled, (s, v) => s.IsTaskDeleteConfirmationEnabled = v, Translator.ToDoSettings_DeleteConfirmation_Header)));
    }

    /// <summary>The choice pop-up with its dependent pop-up under it (side by side on the Mac).</summary>
    private LinearLayout Pair(View first, View second) => Stack(Resource.Dimension.s00pro_space_s, first, second);
}
