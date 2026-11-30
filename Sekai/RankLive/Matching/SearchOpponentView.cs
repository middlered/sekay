// Sekai.RankLive.Matching.SearchOpponentView
namespace Sekai.RankLive.Matching;

class SearchOpponentView
{
    public SearchOpponentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask Hide(float animationDurationInSec, CancellationToken ctx)
    {
        // Async MoveNext: 1716 bytes, 94 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenExtensions.Complete x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 4, 1920 bytes total.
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

    public void ResetParam()
    {
        return;
    }

    public UniTask Show(float animationDurationInSec, CancellationToken ctx)
    {
        // Async MoveNext: 1960 bytes, 115 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenExtensions.Complete x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.RankLive.Matching.SearchOpponentView.StartFadeInOutLoop x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 4, 2096 bytes total.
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

    private UniTask StartFadeInOutLoop(CancellationToken ctx)
    {
        // Async MoveNext: 1492 bytes, 86 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetLoops<object> x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1760 bytes total.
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

    public void UpdateView(float deltaTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s2, s8
        UnresolvedCall();
        // fcmp s0, s8
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnCancel()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
