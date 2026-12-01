// Sekai.ScreenShotUtility
namespace Sekai;

class ScreenShotUtility
{
    public static NativeGallery.Permission CheckPermission()
    {
        TailCall(NativeGallery.CheckPermission);
    }

    public static UniTask<Texture2D> ConvertToTexture2DFromRenderTexture(RenderTexture source)
    {
        // Async MoveNext: 1360 bytes, 70 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: UnityEngine.RenderTexture.set_active x2
        // Async call: UnityEngine.Rendering.AsyncGPUReadback.Request x1
        // Async call: UnityEngine.Rendering.AsyncGPUReadbackRequest.GetData<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Rendering.AsyncGPUReadbackRequest.get_hasError x1
        // Async call: UnityEngine.SystemInfo.get_supportsAsyncGPUReadback x1
        // Async call: UnityEngine.Texture2D..ctor x1
        // Async call: UnityEngine.Texture2D.Apply x1
        // Async call: UnityEngine.Texture2D.LoadRawTextureData<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Texture2D.ReadPixels x1
        // Generated implementations: 2, 1452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static Texture2D CropTexture(Texture2D originalTexture, int offsetX, int offsetY, int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Graphics.Blit(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x25 == 0) goto B9;
        // cmp w8, w27
        // cmp w8, #0
        // cmp w20, w8
        // cmp w20, #0
        UnityEngine.Texture2D.ReadPixels(/* … */);
        UnityEngine.Texture2D.Apply(/* … */);
        UnityEngine.RenderTexture.set_active(/* … */);
        UnityEngine.RenderTexture.ReleaseTemporary(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static UniTask<NativeArray<byte>> EncodeToPNGAsync(NativeArray<byte> bytes, uint width, uint height, bool runOnThreadPool = true)
    {
        // Async MoveNext: 1464 bytes, 75 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Async call: UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat x1
        // Async call: UnityEngine.ImageConversion.EncodeNativeArrayToPNG<__Il2CppFullySharedGenericStructType> x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<byte[]> EncodeToPNGAsync(byte[] bytes, uint width, uint height)
    {
        // Async MoveNext: 900 bytes, 40 blocks, 12 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat x1
        // Async call: UnityEngine.ImageConversion.EncodeArrayToPNG x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<byte[]> ReadbackFromRenderTextureAsync(RenderTexture renderTexture, CancellationToken ct)
    {
        // Async MoveNext: 2264 bytes, 128 blocks, 43 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.Dispose x1
        // Async call: Unity.Collections.NativeArray<__Il2CppFullySharedGenericStructType>.ToArray x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.RenderTexture.set_active x2
        // Async call: UnityEngine.Rendering.AsyncGPUReadback.Request x1
        // Async call: UnityEngine.Rendering.AsyncGPUReadbackRequest.GetData<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Rendering.AsyncGPUReadbackRequest.get_hasError x1
        // Async call: UnityEngine.SystemInfo.get_supportsAsyncGPUReadback x1
        // Async call: UnityEngine.Texture2D..ctor x1
        // Async call: UnityEngine.Texture2D.GetRawTextureData x1
        // Async call: UnityEngine.Texture2D.ReadPixels x1
        // Generated implementations: 3, 2368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<NativeArray<byte>> ReadbackFromRenderTextureNativeAsync(RenderTexture renderTexture, CancellationToken ct)
    {
        // Async MoveNext: 2056 bytes, 117 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.RenderTexture.set_active x2
        // Async call: UnityEngine.Rendering.AsyncGPUReadback.Request x1
        // Async call: UnityEngine.Rendering.AsyncGPUReadbackRequest.GetData<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Rendering.AsyncGPUReadbackRequest.get_hasError x1
        // Async call: UnityEngine.SystemInfo.get_supportsAsyncGPUReadback x1
        // Async call: UnityEngine.Texture2D..ctor x1
        // Async call: UnityEngine.Texture2D.GetRawTextureData<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Texture2D.ReadPixels x1
        // Generated implementations: 3, 2160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static Texture2D Resize(Texture2D source, int newWidth, int newHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        _ = UnityEngine.Texture2D.format;
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w20, #1
        if (ArmCondition.LT) goto B13;
        // cmp w21, #1
        if (ArmCondition.LT) goto B13;
        if (x22 == 0) goto B16;
        goto B18;

    B7:
        // cmp w23, w20
        if (ArmCondition.EQ) goto B13;

    B18:
        // fcmp s0, s10
        if ((w27 & (1UL << 31)) != 0) goto B20;

    B19:
        CallIndirect(x9);
        // fcmp s0, s10
        // cmp w8, w9
        // cmp w8, #0
        CallIndirect(x9);
        // cmp w27, w8
        UnityEngine.Texture2D.GetPixel(/* … */);
        UnityEngine.Texture2D.SetPixel(/* … */);
        // cmp w21, w24
        if (ArmCondition.NE) goto B19;
        goto B7;

    B20:
        CallIndirect(x9);
        // fcmp s0, s10
        // cmp w8, w9
        // cmp w8, #0
        CallIndirect(x9);
        UnityEngine.Texture2D.GetPixel(/* … */);
        UnityEngine.Texture2D.SetPixel(/* … */);
        // cmp w21, w24
        if (ArmCondition.NE) goto B20;
        goto B7;

    B13:
        if (x22 == 0) goto B15;
        UnityEngine.Texture2D.Apply(/* … */);
        return Result();

    B15:
        UnresolvedCall();

    B16:
        // fcmp s0, s9
        CallIndirect(x9);
        // fcmp s0, s9
        // cmp w8, w9
        // cmp w8, #0
        CallIndirect(x9);
        // cmp w21, w8
        // cmp w21, #0
        UnityEngine.Texture2D.GetPixel(/* … */);
        UnresolvedCall();
    }

    public static void SaveToDesktop(NativeArray<byte> data, Action onSuccess, Action onError, int bufferSize = 1)
    {
        if (x3 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public static void SaveToDesktop(byte[] data, Action onSuccess, Action onError)
    {
        if (x2 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public static void SaveToNativeGallery(NativeArray<byte> data, Action onSuccess, Action onError, int bufferSize = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = System.DateTime.Now;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<NativeGallery.MediaSaveCallback>(/* … */);
        NativeGallery.SaveImageToGallery(/* … */);

    B6:
        return;
        goto B12;
        goto B12;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        goto B6;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void SaveToNativeGallery(byte[] data, Action onSuccess, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = System.DateTime.Now;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<NativeGallery.MediaSaveCallback>(/* … */);
        NativeGallery.SaveImageToGallery(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public static void ShowPermissionAskDialog(Action onGranted, Action onDenied)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Sekai.DialogBase.add_OnClose);

    B8:
        UnresolvedCall();
    }

    public static void ShowPermissionDeniedDialog(Action onCloseDialog)
    {
        NativeGallery.CanOpenSettings(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialogWithOpenSetting);

    B2:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialogWithoutOpenSetting);
    }

    private static void ShowPermissionDeniedDialogWithOpenSetting(Action onCloseDialog)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private static void ShowPermissionDeniedDialogWithOpenSettingAndReason(Action onCloseDialog)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private static void ShowPermissionDeniedDialogWithoutOpenSetting(Action onCloseDialog)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
