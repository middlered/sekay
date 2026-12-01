// Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureView
namespace Sekai.Mysekai.MysekaiHousingCompetition.ScreenshotCapture;

class ScreenshotCaptureView
{
    static ScreenshotCaptureView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public ScreenshotCaptureView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        AssetManager.DisposeImmediate(/* … */);
        UnresolvedCall();

    B12:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w9 == 0) goto B14;
        TailCall(DG.Tweening.DOTween.Kill);

    B14:
        UnresolvedCall();
        TailCall(DG.Tweening.DOTween.Kill);

    B11:
        UnresolvedCall();
    }

    public UniTask FadeInAsync()
    {
        // Async MoveNext: 1228 bytes, 65 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenManager.WhiteIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask FadeOutAsync()
    {
        // Async MoveNext: 1228 bytes, 65 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenManager.WhiteOut x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 672 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(Action onCapture)
    {
        Mysekai.MysekaiHousingCompetition.ScreenshotCapture.ScreenshotCaptureView.SetupImage(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    private void SetupImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        if (w8 == 0) goto B8;

    B4:
        if (x21 != 0) goto B9;
        goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        if (x21 == 0) goto B14;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B14;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B14;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B14:
        UnresolvedCall();
    }

    public UniTask ShowAsync()
    {
        // Async MoveNext: 688 bytes, 41 blocks, 14 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 700 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowScreenShotUxAsync()
    {
        // Async MoveNext: 1180 bytes, 65 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenShotUxGenerator.PlayUx x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
