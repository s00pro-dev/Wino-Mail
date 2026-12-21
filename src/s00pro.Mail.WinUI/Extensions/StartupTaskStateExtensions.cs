using Windows.ApplicationModel;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Extensions;

public static class StartupTaskStateExtensions
{
    public static StartupBehaviorResult AsStartupBehaviorResult(this StartupTaskState state)
    {
        switch (state)
        {
            case StartupTaskState.Disabled:
            case StartupTaskState.DisabledByPolicy:
                return StartupBehaviorResult.Disabled;
            case StartupTaskState.DisabledByUser:
                return StartupBehaviorResult.DisabledByUser;
            case StartupTaskState.Enabled:
            case StartupTaskState.EnabledByPolicy:
                return StartupBehaviorResult.Enabled;
            default:
                return StartupBehaviorResult.Fatal;
        }
    }
}
