// Sekai.ScenarioFullScreenTextDialog
namespace Sekai;

class ScenarioFullScreenTextDialog
{
    static ScenarioFullScreenTextDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ScenarioFullScreenTextDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase..ctor);
    }

    protected override void CloseAnimation()
    {
        TailCall(Sekai.DialogBase.DestroyMyself);
    }

    public void Initialize()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    protected override void InitializeAnimation()
    {
        return;
    }

    public void OnClickTapArea()
    {
        if (x0 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OpenAnimation()
    {
        TailJumpIndirect(x2);
    }

    public void Play(ScenarioFullScreenTextDialog.ViewType viewType, string text, string voiceId, Action onFinished)
    {
        Extensions.StringExtensions.TrimStartLine(/* … */);
        if (x22 == 0) goto B5;
        UI.TextAppearFade.Initialize(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private UniTask PlayCinemascope(bool show)
    {
        // Async MoveNext: 1360 bytes, 87 blocks, 30 conditional branches.
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOSizeDelta x2
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Join x2
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.UI.CustomImage.set_Alpha x1
        // Async call: UnityEngine.RectTransform.get_rect x4
        // Async call: UnityEngine.RectTransform.set_sizeDelta x2
        // Generated implementations: 2, 1372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayCore()
    {
        // Async MoveNext: 4448 bytes, 288 blocks, 117 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.SoundManager.PlayVoice x1
        // Async call: Sekai.SoundManager.StopVoiceAll x1
        // Async call: Sekai.UI.TextAppearFade.FadeOutAll x1
        // Async call: Sekai.UI.TextAppearFade.HideAll x1
        // Async call: Sekai.UI.TextAppearFade.Play x1
        // Async call: Sekai.UI.TextAppearFade.ShowAll x2
        // Async call: System.Action..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Time.get_deltaTime x2
        // Generated implementations: 3, 4472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

    public bool get_IsAuto()
    {
        return Result();
    }

    public bool get_IsFastForward()
    {
        return Result();
    }

    public void set_IsAuto(bool value)
    {
        return;
    }

    public void set_IsFastForward(bool value)
    {
        return;
    }

}
