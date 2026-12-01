// Sekai.UIBlurLayerManager
namespace Sekai;

class UIBlurLayerManager
{
    public UIBlurLayerManager()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void Awake()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Disable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Enable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;

    B11:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B11;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private void EndBlurCapture(SekaiUIBlurParameter blur)
    {
        if (x1 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCanvas(Canvas canvas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Extensions.ComponentExtensions.CopyFrom<object>);
    }

    private UniTaskVoid StartBlurCaptureAsync(SekaiUIBlurParameter blur, CancellationToken cts)
    {
        // Async MoveNext: 960 bytes, 62 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public bool get_BlurExecuting()
    {
        return Result();
    }

    public UIBlurLayerManager.Mode get_CaptureMode()
    {
        return Result();
    }

    public bool get_IsBlurExecuting()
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

    public bool get_IsEnabledBlurImage()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_BlurExecuting(bool value)
    {
        return;
    }

    public void set_CaptureMode(UIBlurLayerManager.Mode value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B4;
        TailCall(Sekai.UIBlurLayerManager.Enable);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
