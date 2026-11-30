// Sekai.Utility.DisplayUtility
namespace Sekai.Utility;

class DisplayUtility
{
    public static void ActivateFixedScreenOrientation(bool enable)
    {
        UnityEngine.Screen.set_autorotateToLandscapeLeft(/* … */);
        TailCall(UnityEngine.Screen.set_autorotateToLandscapeRight);
    }

    public static void LoadScreenOrientation()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        UnityEngine.Screen.set_autorotateToLandscapeLeft(/* … */);
        TailCall(UnityEngine.Screen.set_autorotateToLandscapeRight);

    B2:
        UnresolvedCall();
    }

}
