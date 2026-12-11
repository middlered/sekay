// Sekai.Result.RankLivePointResult
namespace Sekai.Result;

class RankLivePointResult
{
    public RankLivePointResult()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask ApplyTierResult(UserRankMatchPutResponseJson json, MasterRankMatchSeason masterSeason, CancellationToken token)
    {
        // Async MoveNext: 2292 bytes, 150 blocks, 63 conditional branches.
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierPointAnimationAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.SetActiveNoRankDemotion x1
        // Async call: Sekai.RankLive.UserRankMatchPutResponseJson.get_TierChangeType x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: Sekai.Result.RankLivePointResult.ApplyTierResultCaseTierDown x1
        // Async call: Sekai.Result.RankLivePointResult.ApplyTierResultCaseTierUp x1
        // Async call: Sekai.Result.RankLivePointResult.TierResult..ctor x1
        // Async call: Sekai.Result.RankLivePointResult.TierResult.IsNotDemotionRank x1
        // Generated implementations: 2, 2304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ApplyTierResultCaseTierDown(RankLivePointResult.TierResult result, CancellationToken token)
    {
        // Async MoveNext: 2260 bytes, 153 blocks, 62 conditional branches.
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.ActivateAllTierPoints x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierDownAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierPointAnimationAsync x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.UpdateInfomationBoard x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x2
        // Generated implementations: 2, 2272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ApplyTierResultCaseTierUp(RankLivePointResult.TierResult result, MasterRankMatchSeason masterSeason, CancellationToken token)
    {
        // Async MoveNext: 3476 bytes, 242 blocks, 101 conditional branches.
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.DeactivateAllTierPoints x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierPointAnimationAsync x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierUpAsync x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.UpdateInfomationBoard x2
        // Async call: Sekai.RankMatchUtility.IsBestGrade x3
        // Async call: Sekai.Result.RankLivePointResult.ShowGradeUpDialog x1
        // Generated implementations: 2, 3488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int CalcTotalBonusPoint(List<MasterRankMatchBonusPointCondition> conditions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B6;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B27;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        _ = MasterRankMatchBonusPointCondition.CalcType;
        // cmp w0, #1
        if (ArmCondition.GT) goto B25;
        if (w0 == 0) goto B13;
        // cmp w0, #1
        if (ArmCondition.NE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        goto B5;

    B25:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w0, #3
        if (ArmCondition.NE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        goto B5;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        goto B5;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        goto B5;

    B17:

    B27:
        return Result();

    B19:
        UnresolvedCall();
    }

    public UniTask EndAnimation(CancellationToken token)
    {
        // Async MoveNext: 1004 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.SetActiveNoRankDemotion x1
        // Generated implementations: 2, 1016 bytes total.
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

    private bool IsGradeUp(MasterRankMatchTier beforeTier, MasterRankMatchTier afterTier)
    {
        if (x1 == 0) goto B5;
        if (x2 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        // cmp w8, w9
        return Result();

    B5:
        UnresolvedCall();
    }

    public void SetData(RankLivePointResult.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.CancellationToken.ThrowIfCancellationRequested(/* … */);
        if (x22 == 0) goto B29;
        if (x8 == 0) goto B29;
        RankMatchUtility.GetMasterRankMatchSeason(/* … */);
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        RankMatchUtility.GetMasterRankMatchTier(/* … */);
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        RankMatchUtility.TryGetUserRankMatchSeason(/* … */);
        if (w0 == 0) goto B13;
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        goto B22;

    B13:
        if (x20 == 0) goto B29;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B16:
        if (w8 == 0) goto B27;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B22:
        if (x21 == 0) goto B29;
        RankMatchUtility.GetMasterRankMatchTierBonusPoint(/* … */);
        if (x0 == 0) goto B29;
        // cmp w24, #0
        RankLive.RankLiveResultPointRewardView.Initialize(/* … */);
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B29:
        UnresolvedCall();
    }

    private UniTask ShowGradeUpDialog(MasterRankMatchSeason masterSeason, MasterRankMatchTier masterBeforeTier, MasterRankMatchTier masterAfterTier, CancellationToken ctx)
    {
        // Async MoveNext: 1160 bytes, 51 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.RankLiveTierRankUpDialog.SetupForRankChange x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowStartGradeDialog(MasterRankMatchSeason masterSeason, MasterRankMatchTier masterAfterTier, CancellationToken ctx)
    {
        // Async MoveNext: 1152 bytes, 51 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.RankLiveTierRankUpDialog.SetupForPlacementFinished x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask StartAnimation(UserRankMatchPutResponseJson resultTierJson, UserRankMatchPutResponseJson bonusPointResultTierJson, RankLiveBonusPointResultJson bonusPointJson, CancellationToken token)
    {
        // Async MoveNext: 7632 bytes, 523 blocks, 198 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x4
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.DeactivateAllTierPoints x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayBonusPointDetailAnimationAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayFrameScaleAnimation x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayGaugeEffectAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierPointAnimationAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.PlayTierUpAsync x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.UpdateBonusTierPointGauge x4
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.UpdateInfomationBoard x1
        // Async call: Sekai.RankLive.Result.RankLiveScoreResultSoundController.PlayScoreDetailPhase02Se x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchSeason x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchTier x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchTierBonusPoint x1
        // Async call: Sekai.RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: Sekai.RankMatchUtility.TryGetUserRankMatchSeason x1
        // Async call: Sekai.Result.RankLivePointResult.ApplyTierResult x2
        // Async call: Sekai.Result.RankLivePointResult.CalcTotalBonusPoint x1
        // Async call: Sekai.Result.RankLivePointResult.ShowStartGradeDialog x1
        // Async call: Sekai.SoundManager.PlaySE x3
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 3, 7744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
