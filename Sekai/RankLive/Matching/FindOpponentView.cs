// Sekai.RankLive.Matching.FindOpponentView
namespace Sekai.RankLive.Matching;

class FindOpponentView
{
    static FindOpponentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public FindOpponentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask ChangeToNextAnimation()
    {
        // Generated implementations: 1, 260 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x20 == 0) goto B8;

    B3:
        UnityEngine.Animator.SetTrigger(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Cysharp.Threading.Tasks.UniTask.WaitUntil);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    private UniTask CountDownCoreAsync(CancellationToken ctx)
    {
        // Async MoveNext: 1944 bytes, 109 blocks, 40 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.DOTween.To x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.ClientConfig.RankLive.get_FixOpponentTimer x1
        // Async call: Sekai.ClientConfig.RankLive.get_FixOpponentTimerWarning x1
        // Async call: Sekai.RankLive.Matching.FindOpponentView.UpdateTimerView x1
        // Async call: Sekai.UI.CustomTextMesh.SetWordingText x1
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 4, 2004 bytes total.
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

    public void HideRelatedView()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void OnClickFixOpponentButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B7:
        UnresolvedCall();
    }

    private void ResetTimer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        _ = ClientConfig.RankLive.FixOpponentTimer;
        RankLive.Matching.FindOpponentView.UpdateTimerView(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySE(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        TailCall(Sekai.RankLive.Matching.FindOpponentView.ResetTimer);

    B12:
        UnresolvedCall();
    }

    public void StartCountDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void StopCountDown()
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void UpdateTimerView(int remainTime, bool warning)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        if (x21 == 0) goto B16;
        CallIndirect(x9);
        if (w20 == 0) goto B15;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySEOneShot(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void add_OnClickOk(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnTimeUpCountDown(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private bool get_IsFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void remove_OnClickOk(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnTimeUpCountDown(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

}
