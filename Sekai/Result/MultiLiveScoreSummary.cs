// Sekai.Result.MultiLiveScoreSummary
namespace Sekai.Result;

class MultiLiveScoreSummary
{
    public MultiLiveScoreSummary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    public void EndGaugeAnimation()
    {
        TailCall(DG.Tweening.TweenExtensions.Complete);
    }

    public void EndTotalScoreIncreaseAnimation()
    {
        TailCall(DG.Tweening.TweenExtensions.Complete);
    }

    public void PlayEndAnimation()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    public UniTask PlayGaugeAnimation(CancellationToken token)
    {
        // Async MoveNext: 712 bytes, 30 blocks, 10 conditional branches.
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 756 bytes total.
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

    public UniTask PlayResultSummaryAnimation(CancellationToken token)
    {
        // Async MoveNext: 1000 bytes, 58 blocks, 25 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1012 bytes total.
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

    public UniTask PlayTotalScoreIncreaseAnimation(CancellationToken token)
    {
        // Async MoveNext: 696 bytes, 33 blocks, 11 conditional branches.
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 760 bytes total.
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

    public void SetData(MultiLiveScoreSummary.Data data)
    {
        // Generated implementations: 3, 140 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B54;
        ResultUtility.GetScoreRankImageName(/* … */);
        if (x21 == 0) goto B54;
        AtlasImage.set_SpriteName(/* … */);
        ResultUtility.GetScoreRankLineImageName(/* … */);
        if (x21 == 0) goto B54;
        AtlasImage.set_SpriteName(/* … */);
        ResultUtility.GetScoreRankColor(/* … */);
        if (x21 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x10 == 0) goto B54;
        // cmp w9, w10
        if (ArmCondition.NE) goto B33;
        goto B14;

    B12:
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        if (x8 == 0) goto B54;

    B14:
        if (x8 == 0) goto B54;
        // cmp x28, x8
        if (ArmCondition.GE) goto B33;
        UnresolvedCall();
        CallConstructor<Result.MultiLiveScoreSummary.<>c__DisplayClass18_0>(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        // cmp x28, x9
        if (ArmCondition.HS) goto B55;
        if (x22 == 0) goto B54;
        UnresolvedCall();
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x0 == 0) goto B29;
        _ = UserMultiLiveClearScoreResponse.ClearType;
        if (x8 == 0) goto B54;
        // cmp x28, x9
        if (ArmCondition.HS) goto B55;
        if (x0 == 0) goto B54;
        // cmp w22, #4
        ScreenMultiLiveResultMemberScoreSummaryPlayerCell.Setup(/* … */);
        // cmp w22, #4
        if (ArmCondition.NE) goto B13;
        if (x0 != 0) goto B12;
        goto B54;

    B29:
        if (x8 == 0) goto B54;
        // cmp x28, x9
        if (ArmCondition.HS) goto B55;
        if (x0 == 0) goto B54;
        ScreenMultiLiveResultMemberScoreSummaryPlayerCell.Setup(/* … */);
        goto B13;

    B33:
        if (x8 == 0) goto B54;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x1 != 0) goto B61;
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B61:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Result.MultiLiveScoreSummary.SetupScoreGauge(/* … */);
        if (w8 == 0) goto B64;
        if (x1 != 0) goto B65;
        goto B37;

    B64:
        UnresolvedCall();
        if (x1 != 0) goto B65;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B54;
        FillNumber.SetNumber(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        // cmp w22, #0
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B54;
        CallIndirect(x9);
        return;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    private void SetupScoreGauge(MultiLiveScoreSummary.Data data)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveScoreData>(/* … */);
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        Result.MultiLiveResultScoreGauge.Setup(/* … */);
        if (x0 == 0) goto B18;
        Result.MultiLiveResultScoreGauge.SetMemberScore(/* … */);
        if (x0 == 0) goto B18;
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
    }

    public void UpdateScore(int score)
    {
        return;
    }

}
