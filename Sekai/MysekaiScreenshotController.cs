// Sekai.MysekaiScreenshotController
namespace Sekai;

class MysekaiScreenshotController
{
    public MysekaiScreenshotController(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        TailCall(Unresolved);
    }

    private void OnEndFrameRendering(ScriptableRenderContext context, Camera[] cameras)
    {
        return;
    }

    public UniTask TakeMysekaiScreenshotAsync(CancellationToken ct)
    {
        // Async MoveNext: 2904 bytes, 133 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.MysekaiScreenshotController.WaitEndFrameRendering x1
        // Async call: Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.EndCaptureAll x1
        // Async call: Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.StartCapture x1
        // Async call: Sekai.ScreenShotUtility.EncodeToPNGAsync x1
        // Async call: Sekai.ScreenShotUtility.ReadbackFromRenderTextureAsync x1
        // Async call: Sekai.ScreenShotUtility.SaveToNativeGallery x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.RenderTexture.GetTemporary x1
        // Async call: UnityEngine.RenderTexture.ReleaseTemporary x1
        // Async call: UnityEngine.Screen.get_height x1
        // Async call: UnityEngine.Screen.get_width x1
        // Generated implementations: 5, 2940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> WaitEndFrameRendering(CancellationToken ct)
    {
        // Async MoveNext: 1380 bytes, 73 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Rendering.RenderPipelineManager.add_endFrameRendering x1
        // Async call: UnityEngine.Rendering.RenderPipelineManager.remove_endFrameRendering x2
        // Generated implementations: 2, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
