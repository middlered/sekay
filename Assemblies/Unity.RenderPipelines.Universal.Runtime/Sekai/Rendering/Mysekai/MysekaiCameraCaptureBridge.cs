// Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge
namespace Sekai.Rendering.Mysekai;

class MysekaiCameraCaptureBridge
{
    static MysekaiCameraCaptureBridge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private static void AddCamera(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B7;
        if (w9 == 0) goto B11;
        return;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public static void EndCapture(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B7;
        if (w9 == 0) goto B11;
        return;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public static void EndCaptureAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool IsCameraActive(Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static void LogWarning(string message)
    {
        return;
    }

    public static void ResetFilter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetFilter);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetFilter);
    }

    public static void SetDofActive(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void SetFilter(MysekaCameraCaptureFilterType filterType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B18;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B14:
        Rendering.Mysekai.MysekaCameraCaptureFilterDataLoader.LoadFromResource(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B10:
        UnresolvedCall();
        goto B14;
    }

    public static void StartCapture(Camera camera, RenderTexture renderTexture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B34:
        Rendering.Mysekai.MysekaiCameraCaptureBridge.AddCamera(/* … */);
        if (w8 == 0) goto B38;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B21;

    B6:
        if (w8 == 0) goto B41;

    B35:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B8:
        if (w8 == 0) goto B24;

    B9:
        if (x8 == 0) goto B25;

    B10:
        if (w8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B37:
        if (w8 == 0) goto B40;

    B14:
        TailCall(UnityEngine.Rendering.RTHandleExtension.SetRenderTexture);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B16:
        UnresolvedCall();
        Rendering.Mysekai.MysekaiCameraCaptureBridge.AddCamera(/* … */);
        if (w8 != 0) goto B4;

    B38:
        UnresolvedCall();
        goto B4;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B40:
        UnresolvedCall();
        goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B24:
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        if (w8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B28:
        if (w8 == 0) goto B33;

    B43:
        TailCall(Unresolved);

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B33:
        UnresolvedCall();
        goto B43;
    }

    public static float get_DofIntensity()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static MysekaCameraCaptureFilterData get_FilterData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static MysekaCameraCaptureFilterType get_FilterType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static RTHandle get_ScreenshotTextureHandle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static RenderTexture get_TargetRenderTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B12;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 == 0) goto B10;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B10:
        return Result();
    }

    public static void set_DofIntensity(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static void set_FilterData(MysekaCameraCaptureFilterData value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    private static void set_FilterType(MysekaCameraCaptureFilterType value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_ScreenshotTextureHandle(RTHandle value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Unresolved);
    }

}
