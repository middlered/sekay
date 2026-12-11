// Sekai.RankLive.RankLiveResultPointRewardView
namespace Sekai.RankLive;

class RankLiveResultPointRewardView
{
    public RankLiveResultPointRewardView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ActivateAllTierPoints()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        RankLive.TierPointIconView.Activate(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    private string BonusPointValueText(string calcTypeStr, int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        System.String.ToUpper(/* … */);
        System.String.Concat(/* … */);
        if (w9 == 0) goto B11;
        WordingManager.Get(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B11:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public void DeactivateAllTierPoints()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        RankLive.TierPointIconView.Deactivate(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void DeactiveAllClassView()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.RankLive.RankIconView.DeactiveAllClassView);

    B6:
        UnresolvedCall();
    }

    public void Finalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        goto B4;

    B21:
        UnityEngine.Object.Destroy(/* … */);

    B4:
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w20, w21
        if (ArmCondition.GE) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B21;
        UnresolvedCall();
        goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void ForceShowBonusPointDetail(List<MasterRankMatchBonusPointCondition> clearConditions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        RankLive.RankLiveResultPointRewardView.GenerateConditionText(/* … */);
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B20;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B20;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B20;
        TailJumpIndirect(x2);

    B20:
        UnresolvedCall();
    }

    private string GenerateConditionText(List<MasterRankMatchBonusPointCondition> conditions)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 != 0) goto B10;
        goto B58;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B58;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        System.String.ToUpper(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        RankLive.RankLiveResultPointRewardView.BonusPointValueText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B20:
        if (w8 == 0) goto B56;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B64;

    B31:
        goto B33;

    B60:
        CP.LogUtility.LogError(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B27;

    B33:
        if (x20 == 0) goto B58;
        System.Text.StringBuilder.AppendLine(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        System.String.ToUpper(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        WordingManager.Get(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        RankLive.RankLiveResultPointRewardView.BonusPointValueText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B47;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B43:
        if (w8 == 0) goto B51;

    B44:
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B45:
        if (w8 != 0) goto B60;
        goto B61;

    B47:
        System.Text.StringBuilder.AppendFormat(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B33;
        goto B27;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B61:
        UnresolvedCall();
        goto B60;

    B62:
        if (x20 == 0) goto B58;
        System.Text.StringBuilder.AppendFormat(/* … */);
        // cmp w8, #2
        if (ArmCondition.GE) goto B31;

    B64:
        if (x20 == 0) goto B58;

    B27:
        CallIndirect(x9);
        if (x0 == 0) goto B58;
        System.String.TrimEnd(/* … */);
        return Result();

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B58:
        UnresolvedCall();
    }

    public void Initialize(MasterRankMatchSeason masterSeason, MasterRankMatchTier masterTier, int tierPoint, int bonusPoint, MasterRankMatchTierBonusPoint masterTierBonusPoint, int remainingPlacementCount, bool forceShowPlacementView)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x27 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x27 == 0) goto B16;

    B6:
        CallIndirect(x9);
        // cmp w24, #0
        RankLive.RankLiveResultPointRewardView.UpdateInfomationBoard(/* … */);
        if ((w24 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B16;
        RankLive.RankIconView.RefreshNotFixed(/* … */);
        if (x0 != 0) goto B30;
        goto B16;

    B10:
        if (x0 == 0) goto B16;
        RankLive.RankIconView.Refresh(/* … */);
        if (x0 == 0) goto B16;

    B30:
        RankLive.RankIconView.SetLoopEffect(/* … */);
        if (x21 == 0) goto B14;
        goto B15;

    B14:

    B15:
        TailCall(Sekai.RankLive.RankLiveResultPointRewardView.UpdateBonusPointGauge);

    B16:
        UnresolvedCall();
    }

    public UniTask PlayBonusPointDetailAnimationAsync(List<MasterRankMatchBonusPointCondition> clearConditions, float duration, CancellationToken ctx)
    {
        // Async MoveNext: 1568 bytes, 101 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x2
        // Async call: DG.Tweening.ShortcutExtensions46.DOColor x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOSizeDelta x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.GenerateConditionText x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: TMPro.TMP_Text.get_rectTransform x2
        // Async call: UnityEngine.RectTransform.get_sizeDelta x3
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1580 bytes total.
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

    public UniTask PlayFrameScaleAnimation(float endValue, float duration, CancellationToken ctx)
    {
        // Async MoveNext: 1036 bytes, 54 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x4
        // Async call: DG.Tweening.ShortcutExtensions.DOScaleY x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1048 bytes total.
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

    public UniTask PlayGaugeEffectAsync(CancellationToken ctx)
    {
        // Async MoveNext: 972 bytes, 60 blocks, 25 conditional branches.
        // Async call: Coffee.UIExtensions.UIParticle.Play x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Generated implementations: 2, 984 bytes total.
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

    public UniTask PlayTierDownAsync(MasterRankMatchTier nextTier, bool changeRank, CancellationToken ctx)
    {
        // Async MoveNext: 1528 bytes, 102 blocks, 43 conditional branches.
        // Async call: Sekai.RankLive.RankIconView.PlayRankDownAnimation x1
        // Async call: Sekai.RankLive.RankIconView.PlaySubtractionClassAnimation x1
        // Generated implementations: 2, 1540 bytes total.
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

    public UniTask PlayTierPointAnimationAsync(bool isBestGrade, int current, int next, float delaySec, CancellationToken ctx)
    {
        // Async MoveNext: 5216 bytes, 361 blocks, 144 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.UpdateBestGradeTierPoint x2
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.<>c__DisplayClass31_0..ctor x1
        // Async call: Sekai.RankLive.RankLiveResultPointRewardView.<>c__DisplayClass31_1..ctor x1
        // Async call: Sekai.RankLive.TierPointIconView.Activate x2
        // Async call: Sekai.RankLive.TierPointIconView.Deactivate x1
        // Async call: Sekai.RankLive.TierPointIconView.PlayAddtiveAnimation x1
        // Async call: Sekai.RankLive.TierPointIconView.PlaySubtractionAnimation x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x7
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x5
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 4, 5284 bytes total.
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

    public UniTask PlayTierUpAsync(MasterRankMatchTier nextTier, bool changeRank, CancellationToken ctx)
    {
        // Async MoveNext: 1528 bytes, 102 blocks, 43 conditional branches.
        // Async call: Sekai.RankLive.RankIconView.PlayAdditiveClassAnimationAsync x1
        // Async call: Sekai.RankLive.RankIconView.PlayRankUpAnimation x1
        // Generated implementations: 2, 1540 bytes total.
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

    public void RefreshRankIcon(bool isPlacement, MasterRankMatchSeason masterSeason, MasterRankMatchTier tier)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLive.RankIconView.RefreshNotFixed);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLive.RankIconView.Refresh);

    B5:
        UnresolvedCall();
    }

    public void RefreshTierNameText(MasterRankMatchTier masterTier, MasterRankMatchGrade masterGrade, MasterRankMatchClass masterClass)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetRankLiveGradeIconName(/* … */);
        if (x23 == 0) goto B12;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x22 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetRankLiveGradeIconName(/* … */);
        if (x21 == 0) goto B12;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B12:
        UnresolvedCall();
    }

    public void SetActiveNoRankDemotion(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void StopFrameAnimation()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Transform.set_localScale);

    B7:
        UnresolvedCall();
    }

    private void UpdateBestGradeTierPoint(int point)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateBonusPointGauge(int point, int maxPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B12;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B5:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B12;
        UIPartsGaugeExp.UpdateView(/* … */);
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateBonusTierPointGauge(int point, int maxPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B12;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B5:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B12;
        UIPartsGaugeExp.UpdateView(/* … */);
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateInfomationBoard(MasterRankMatchTier masterTier, int tierPoint)
    {
        TailCall(Sekai.RankLive.RankLiveResultPointRewardView.UpdateInfomationBoard);
    }

    public void UpdateInfomationBoard(MasterRankMatchTier masterTier, int tierPoint, int remainingPlacementCount)
    {
        // cmp w3, #0
        TailCall(Sekai.RankLive.RankLiveResultPointRewardView.UpdateInfomationBoard);
    }

    public void UpdateInfomationBoard(MasterRankMatchTier masterTier, int tierPoint, int remainingPlacementCount, bool isPlacement)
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
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        RankMatchUtility.GetMasterRankMatchClass(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B50;
        CallIndirect(x9);
        goto B43;

    B14:
        RankLive.RankLiveResultPointRewardView.RefreshTierNameText(/* … */);
        if (x8 == 0) goto B17;
        if (w23 == 0) goto B19;

    B16:
        TailCall(Sekai.RankLive.RankLiveResultPointRewardView.UpdateBestGradeTierPoint);

    B17:
        if (x21 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w23 != 0) goto B16;

    B19:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B25;

    B53:
        RankLive.TierPointIconView.Deactivate(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B40;

    B25:
        if (x24 == 0) goto B50;
        // cmp w23, w8
        if (ArmCondition.LT) goto B32;
        if (x25 == 0) goto B50;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();

    B32:
        // cmp w23, w19
        if (ArmCondition.GE) goto B37;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        RankLive.TierPointIconView.Activate(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B25;
        goto B40;

    B37:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B53;

    B50:
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);

    B43:
        return;
    }

}
