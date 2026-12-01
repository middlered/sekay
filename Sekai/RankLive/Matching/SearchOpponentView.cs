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
        // Async MoveNext: 1656 bytes, 91 blocks, 32 conditional branches.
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
        // Generated implementations: 4, 1860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        // Async MoveNext: 1900 bytes, 112 blocks, 38 conditional branches.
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
        // Generated implementations: 4, 2036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask StartFadeInOutLoop(CancellationToken ctx)
    {
        // Async MoveNext: 1452 bytes, 83 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetLoops<object> x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1720 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
