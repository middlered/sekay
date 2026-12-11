// Sekai.MultiplayServerTypeGuard
namespace Sekai;

class MultiplayServerTypeGuard
{
    public static void LogAuthentication(MultiplayCore.ServerType serverType)
    {
        return;
    }

    public static bool TryGetExpectedForMultiLive(LiveRuleType liveRuleType, out MultiplayCore.ServerType expected)
    {
        // cmp w0, #1
        // cmp w0, #0
        return Result();
    }

    public static void VerifyMultiLive(string route, MultiplayCore.ServerType actual, LiveRuleType liveRuleType)
    {
        return;
    }

}
