// Sekai.Result.LiveReward
namespace Sekai.Result;

class LiveReward
{
    public LiveReward()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddLimitedRewardThumbnails(LimitedTermScoreRankRewardResult[] limitedRewards)
    {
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
        if (x22 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B6;

    B5:
        // cmp w26, w8
        if (ArmCondition.GE) goto B38;

    B6:
        if (x23 == 0) goto B39;
        _ = LimitedTermScoreRankRewardResult.ScoreRankRewardType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B12;
        if (w0 != 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B41;

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B41;

    B14:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B41;

    B16:
        _ = LimitedTermScoreRankRewardResult.ScoreRankRewardType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B18:
        if (w8 == 0) goto B36;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B41:
        if (x27 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        LiveResultRewardBox.Setup(/* … */);
        if (x23 == 0) goto B39;
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B27;
        goto B5;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    public LiveResultRewardBox CreateLiveResultRewardBox(UserResource resource, string scoreRankStr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B5;
        LiveResultRewardBox.Setup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B4:
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.StopSE);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void PlayEndAnimation(CancellationToken token)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.AnimatorExtensions.PlayAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Animator.Update(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.StopSE(/* … */);

    B7:
        DG.Tweening.TweenExtensions.Complete(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UIPartsGaugeExp.Setup(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private UniTask PlayExpGauge(CancellationToken token)
    {
        // Async MoveNext: 1084 bytes, 53 blocks, 18 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.UIPartsGaugeExp.SetupAsync x1
        // Async call: Sekai.UIPartsGaugeExp.EaseInfo..ctor x1
        // Generated implementations: 2, 1096 bytes total.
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

    private UniTask PlayLiveMissionPointAnimation(CancellationToken token)
    {
        // Async MoveNext: 872 bytes, 50 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.LiveResultLiveMission.LiveMissionPointAnimationProcess x1
        // Async call: Sekai.LiveResultLiveMission.SetFinalDisplay x1
        // Generated implementations: 2, 884 bytes total.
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

    private UniTask PlayRewardAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 2492 bytes, 141 blocks, 53 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: Sekai.LiveResultRewardBox.Play x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Generated implementations: 3, 2612 bytes total.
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

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 1952 bytes, 83 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: DG.Tweening.ShortcutExtensions.DOLocalMoveX x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x5
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Transform.get_localPosition x3
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 3, 1968 bytes total.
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

    public void SetData(LiveReward.Data data)
    {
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
        if (x25 == 0) goto B50;
        // cmp w20, #1
        if (ArmCondition.LT) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterBoost(/* … */);
        if (x0 == 0) goto B50;
        if (x8 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B50;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B52;

    B10:
        if (w8 == 0) goto B51;
        UnresolvedCall();
        if (x22 == 0) goto B50;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x27 != 0) goto B16;
        goto B50;

    B14:
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x27 == 0) goto B50;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B19;

    B18:
        // cmp w20, w8
        if (ArmCondition.GE) goto B27;

    B19:
        if (x23 == 0) goto B50;
        _ = UserResource.ResourceType;
        if (w0 == 0) goto B18;
        System.Enum.ToString(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B50;
        LiveResultRewardBox.Setup(/* … */);
        if (x24 == 0) goto B50;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B19;

    B27:
        if (x20 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B30:
        // cmp w27, w8
        if (ArmCondition.HS) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B50;
        LiveResultRewardBox.Setup(/* … */);
        if (x23 == 0) goto B50;
        UnresolvedCall();
        // cmp w27, w8
        if (ArmCondition.LT) goto B30;

    B37:
        if (x1 == 0) goto B39;
        Result.LiveReward.AddLimitedRewardThumbnails(/* … */);

    B39:
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        UIPartsGaugeExp.Setup(/* … */);
        if (x8 == 0) goto B50;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B50;
        CallIndirect(x9);
        if (x8 == 0) goto B50;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B50;
        CallIndirect(x9);
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B50;
        // cmp w9, #0
        LiveResultLiveMission.Initialize(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
    }

}
