// Sekai.Result.RankLiveScorePanel
namespace Sekai.Result;

class RankLiveScorePanel
{
    public RankLiveScorePanel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayEndAnimation()
    {
        // Async MoveNext: 1268 bytes, 73 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayMoviesAsync(CancellationToken externalCt)
    {
        // Async MoveNext: 1600 bytes, 96 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.RankMatchScoreDetailPlayerView.PlayMemorialAnimationAsync x2
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1612 bytes total.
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

    public void SetData(RankLiveScorePanel.Data data, Action<long> onClickOtherProfile)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B17;
        RankMatchScoreDetailPlayerView.Initialize(/* … */);
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B17;
        RankMatchScoreDetailPlayerView.Initialize(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        RankMatchScoreDetailView.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B17;
        CardMemorialUtility.CanPlayMemorialAnimation(/* … */);
        if (x8 == 0) goto B17;
        CardMemorialUtility.CanPlayMemorialAnimation(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void SetProfileButtonActive(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public UniTask Show(CancellationToken token)
    {
        // Async MoveNext: 736 bytes, 29 blocks, 11 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Result.RankLiveScorePanel.UpdateLateFastResult x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 748 bytes total.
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

    private UniTask ShowProfileButton(CancellationToken token)
    {
        // Async MoveNext: 656 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 668 bytes total.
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

    private UniTask StopMemorialAnimationsAsync()
    {
        // Async MoveNext: 1388 bytes, 83 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.RankMatchScoreDetailPlayerView.StopMemorialAnimationAsync x2
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateLateFastResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        if (ArmCondition.EQ) goto B22;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        return;

    B11:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        goto B14;

    B22:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        return;

    B24:
        UnresolvedCall();
    }

}
