// Sekai.Core.XR.VRLoader
namespace Sekai.Core.XR;

class VRLoader
{
    static VRLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public VRLoader()
    {
        TailCall(UnityEngine.XR.Management.XRLoaderHelper..ctor);
    }

    private static void CardboardSDKInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.safeArea;
        _ = UnityEngine.Screen.safeArea;
        _ = UnityEngine.Screen.safeArea;
        _ = UnityEngine.Screen.safeArea;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s8, s0
        // fcmp s9, s0
        // fcmp s10, s0
        // fcmp s11, s0
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        _ = Google.XR.Cardboard.Widget.CloseButtonRenderRect;
        _ = Google.XR.Cardboard.Widget.GearButtonRenderRect;
        _ = Google.XR.Cardboard.Widget.AlignmentRect;
        UnresolvedCall();
        if (x24 == 0) goto B8;
        UnityEngine.Texture.GetNativeTexturePtr(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B8;
        UnityEngine.Texture.GetNativeTexturePtr(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Texture2D.whiteTexture;
        if (x0 == 0) goto B8;
        UnityEngine.Texture.GetNativeTexturePtr(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.XR.VRLoader.CardboardSDKInitialize(/* … */);
        UnityEngine.XR.Management.XRLoaderHelper.CreateSubsystem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.XR.Management.XRLoaderHelper.CreateSubsystem<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public override bool Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.XR.Management.XRLoaderHelper.StartSubsystem<object>(/* … */);
        UnityEngine.XR.Management.XRLoaderHelper.StartSubsystem<object>(/* … */);
        return Result();
    }

    public override bool Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.XR.Management.XRLoaderHelper.StopSubsystem<object>(/* … */);
        UnityEngine.XR.Management.XRLoaderHelper.StopSubsystem<object>(/* … */);
        return Result();
    }

    public LoaderType get_Type()
    {
        return Result();
    }

}
