// Sekai.Replay.ReplayHooks
namespace Sekai.Replay;

class ReplayHooks
{
    public static void OnApiAborted(string url, object requestKey)
    {
        return;
    }

    public static void OnApiRequest(string url, byte[] requestBody, object requestKey)
    {
        return;
    }

    public static void OnApiResponse(string url, int statusCode, byte[] responseBody, object requestKey)
    {
        return;
    }

    public static void OnLiveSpriteClick(GameObject target)
    {
        return;
    }

    public static void OnPlayModeChanged(PlayMode previous, PlayMode current)
    {
        return;
    }

    public static void OnSceneRequested(SceneManager.Scene scene)
    {
        return;
    }

    public static void OnScreenChange(MenuScreenType screenType)
    {
        return;
    }

    public static void OnScreenPop(MenuScreenType screenType)
    {
        return;
    }

    public static void OnScreenPush(MenuScreenType screenType)
    {
        return;
    }

    public static void SetInLive(bool inLive)
    {
        return;
    }

}
