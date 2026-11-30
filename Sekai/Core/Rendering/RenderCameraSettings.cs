// Sekai.Core.Rendering.RenderCameraSettings
namespace Sekai.Core.Rendering;

class RenderCameraSettings
{
    static RenderCameraSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public RenderCameraSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 != 0) goto B10;
        if (w8 == 0) goto B13;

    B8:
        if (x0 == 0) goto B14;

    B9:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if (x0 != 0) goto B9;

    B14:
        UnresolvedCall();
    }

    public static RenderCameraSettings.Data GetSettingData(Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B11;

    B6:
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x21 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp x8, #0

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B6:
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x19 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateBlurAlpha(float alpha)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void UpdateRenderQuality(VLQuality quality)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;

    B3:
        if (w20 != 0) goto B13;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B14;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        // cmp w20, #2
        if (ArmCondition.NE) goto B3;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 == 0) goto B22;
        goto B16;

    B13:

    B14:
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 == 0) goto B22;

    B16:
        _ = UnityEngine.Screen.width;
        // cmp w0, w8
        if (ArmCondition.NE) goto B20;
        _ = UnityEngine.Screen.height;
        // cmp w0, w8
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B22;
        return;

    B20:
        if (x8 == 0) goto B22;
        return;

    B22:
        UnresolvedCall();
    }

    public void UpdateRenderQualityStreaming(VLQuality quality)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B9;
        if (w20 != 0) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Live.ScreenConfig.DownResolutionStreaming(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 == 0) goto B20;
        goto B17;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Live.ScreenConfig.DownResolutionStreaming(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 != 0) goto B17;
        goto B20;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Live.ScreenConfig.DownResolutionStreaming(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 == 0) goto B20;

    B17:
        return;

    B18:
        if (x8 == 0) goto B20;
        return;

    B20:
        UnresolvedCall();
    }

    public RenderCameraSettings.Data get_SettingData()
    {
        return Result();
    }

}
