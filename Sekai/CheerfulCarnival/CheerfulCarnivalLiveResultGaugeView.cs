// Sekai.CheerfulCarnival.CheerfulCarnivalLiveResultGaugeView
namespace Sekai.CheerfulCarnival;

class CheerfulCarnivalLiveResultGaugeView
{
    public CheerfulCarnivalLiveResultGaugeView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayOneShotAsync(int ownPartyScore, int opponentPartyScore, float duration, CancellationToken ctx)
    {
        // Async MoveNext: 6268 bytes, 334 blocks, 117 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x3
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x6
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x6
        // Async call: DG.Tweening.DOTween.To x6
        // Async call: DG.Tweening.TweenCallback..ctor x2
        // Async call: DG.Tweening.TweenExtensions.Kill x4
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x2
        // Async call: Sekai.CheerfulCarnival.CheerfulCarnivalLiveResultGaugeView.PlayResultAnimationAsync x3
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.LiveResultNumberCountup.Play x4
        // Async call: Sekai.LiveResultNumberCountup.Setup x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.MonoBehaviour.StopAllCoroutines x2
        // Async call: UnityEngine.Random.Range x2
        // Async call: UnityEngine.RectTransform.get_sizeDelta x3
        // Async call: UnityEngine.RectTransform.set_sizeDelta x2
        // Generated implementations: 18, 7012 bytes total.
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

    private UniTask PlayResultAnimationAsync(Animator targetAnimator, CancellationToken ctx)
    {
        // Async MoveNext: 1480 bytes, 90 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Animator.GetCurrentAnimatorStateInfo x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.AnimatorStateInfo.get_fullPathHash x1
        // Async call: UnityEngine.AnimatorStateInfo.get_normalizedTime x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayTeamResultGaugeOutAnimation(CancellationToken ctx)
    {
        // Async MoveNext: 1184 bytes, 78 blocks, 33 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x3
        // Generated implementations: 2, 1196 bytes total.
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

    public Action<BattleLiveResultType> get_OnViewResultStatus()
    {
        return Result();
    }

    public void set_OnViewResultStatus(Action<BattleLiveResultType> value)
    {
        TailCall(Unresolved);
    }

}
