// Sekai.Core.XR.GyroLoader
namespace Sekai.Core.XR;

class GyroLoader
{
    static GyroLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public GyroLoader()
    {
        TailCall(UnityEngine.XR.Management.XRLoaderHelper..ctor);
    }

    private static void CardboardSDKInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static void CardboardUnity_initializeAndroid(IntPtr context)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x8);
        return;

    B2:
        UnresolvedCall();
        CallIndirect(x8);
        return;
    }

    private static void CardboardUnity_setScreenParams(int x, int y, int width, int height)
    {
        TailCall(Unresolved);
    }

    private static void CardboardUnity_setWidgetCount(int count)
    {
        TailCall(Unresolved);
    }

    private static void CardboardUnity_setWidgetParams(int i, IntPtr texture, int x, int y, int width, int height)
    {
        TailCall(Unresolved);
    }

    public override bool Deinitialize()
    {
        return Result();
    }

    public override bool Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B11;
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.XR.Management.XRLoaderHelper.CreateSubsystem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public override bool Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.XR.Management.XRLoaderHelper.StartSubsystem<object>(/* … */);
        _ = UnityEngine.Screen.orientation;
        // cmp w0, #3
        UnityEngine.Screen.set_autorotateToLandscapeLeft(/* … */);
        UnityEngine.Screen.set_autorotateToLandscapeRight(/* … */);
        return Result();
    }

    public override bool Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.XR.Management.XRLoaderHelper.StopSubsystem<object>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #0
        UnityEngine.Screen.set_autorotateToLandscapeLeft(/* … */);
        UnityEngine.Screen.set_autorotateToLandscapeRight(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public LoaderType get_Type()
    {
        return Result();
    }

}
