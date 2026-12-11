// Sekai.Result.MultiLivePartyScoreDetail
namespace Sekai.Result;

class MultiLivePartyScoreDetail
{
    public MultiLivePartyScoreDetail()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    private List<MultiLiveUtility.MemberRankRow> BuildRankingRows(MultiLivePartyScoreDetail.Data data)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B22;
        goto B5;

    B18:

    B19:
        Result.MultiLivePartyScoreDetail.GetRemainingLife(/* … */);
        System.Int64.Parse(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B4:
        // cmp x21, #5
        if (ArmCondition.EQ) goto B21;

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp x21, x9
        if (ArmCondition.GE) goto B4;
        if (x25 == 0) goto B23;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x25 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B18;
        // cmp x21, x8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B19;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B23:
        UnresolvedCall();
    }

    private Dictionary<long, int> ComputeCustomRoomTechnicalRanks(MultiLivePartyScoreDetail.Data data)
    {
        Result.MultiLivePartyScoreDetail.BuildRankingRows(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.RankRowsByCompetition);
    }

    private int GetMemberScoreAt(MultiLivePartyScoreDetail.Data data, int index, UserMultiLiveClearScoreResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B6;
        // cmp w8, w19
        if (ArmCondition.LE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        if (x20 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    private int GetRemainingLife(MultiLivePartyScoreDetail.Data data, string userIdStr)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B15;
        if ((w19 & (1UL << 31)) != 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;

    B14:
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private void OnClickConfirmSelectedScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.Dialog.ConfirmCustomRoomMusicScoreDialog.Show);

    B5:
        return;
    }

    private void OnClickMemberScore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x0 == 0) goto B10;
        MultiLiveMemberScoreDetailSubWindowDialog.Setup(/* … */);
        TailCall(Sekai.MultiLiveMemberScoreDetailSubWindowDialog.PlayMemorialAnimations);

    B10:
        UnresolvedCall();
    }

    public UniTaskVoid PlayEndAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1424 bytes, 73 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.MultiLivePartyScoreDetail.SetVisibleAndTouchable x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public UniTask PlayHighLightAnimation(CancellationToken token)
    {
        // Async MoveNext: 1072 bytes, 72 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.MultiLiveResultMemberScoreDetailPlayerCell.CheckHighLight x1
        // Async call: Sekai.MultiLiveResultMemberScoreDetailPlayerCell.PlayHighlight x1
        // Async call: Sekai.MultiLiveResultMemberScoreDetailPlayerCell.ShowEffect x1
        // Generated implementations: 2, 1084 bytes total.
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

    private void PlayMemorialAnimations()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        MultiLiveResultMemberScoreDetailPlayerCell.PlayMemorialAnimation(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 2024 bytes, 130 blocks, 52 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.MultiLivePartyScoreDetail.SetVisibleAndTouchable x1
        // Async call: Sekai.Result.MultiLivePartyScoreDetail.ShowEffectAll x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 2036 bytes total.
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

    public UniTask SetActiveConfirmSelectedScoreButton(bool active, CancellationToken token)
    {
        // Async MoveNext: 748 bytes, 44 blocks, 15 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 760 bytes total.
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

    public UniTask SetActivePlayerDetailButton(bool active, CancellationToken token)
    {
        // Async MoveNext: 716 bytes, 39 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetActivePlayerDetailClickable(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void SetData(MultiLivePartyScoreDetail.Data data, Action<long> onPushedOpenProfileButton)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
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

    B47:
        UnresolvedCall();
        if (x20 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        Result.MultiLivePartyScoreDetail.BuildRankingRows(/* … */);
        Multiplay.MultiLiveUtility.RankRowsByCompetition(/* … */);
        goto B62;

    B5:

    B62:
        goto B8;

    B63:
        MultiLiveResultMemberScoreDetailPlayerCell.SetupEmpty(/* … */);
        // cmp x23, #5
        if (ArmCondition.EQ) goto B54;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp x23, x9
        if (ArmCondition.HS) goto B45;
        if (x24 == 0) goto B41;
        UnresolvedCall();
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x26 == 0) goto B68;
        if (x8 == 0) goto B41;
        if (x28 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<MultiLiveResultMemberScoreDetailPlayerCell.ViewData>(/* … */);
        // cmp x23, x8
        if (ArmCondition.GE) goto B68;
        if (x24 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp x23, x8
        if (ArmCondition.GE) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B29;

    B68:
        if (x8 == 0) goto B41;
        // cmp x23, x9
        if (ArmCondition.HS) goto B45;
        if (x0 != 0) goto B63;
        goto B41;

    B28:

    B29:
        if (x9 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x19 == 0) goto B33;
        System.Int64.Parse(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0

    B33:
        _ = UserMultiLiveClearScoreResponse.ClearType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B35;
        goto B70;

    B35:
        _ = UserMultiLiveClearScoreResponse.ClearType;
        // cmp w0, #2

    B70:
        if (x8 == 0) goto B41;
        // cmp x23, x9
        if (ArmCondition.HS) goto B45;
        if (x0 == 0) goto B41;
        MultiLiveResultMemberScoreDetailPlayerCell.Setup(/* … */);
        // cmp x23, #5
        if (ArmCondition.NE) goto B8;

    B54:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B61;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B61;
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B41;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B61:
        return;

    B41:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    private void SetVisibleAndTouchable(bool isVisible)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x0 == 0) goto B20;
        // cmp w19, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x23 != 0) goto B10;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B20;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B13;

    B12:
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if (x20 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void ShowEffectAll()
    {
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        if (x0 == 0) goto B16;
        MultiLiveResultMemberScoreDetailPlayerCell.ShowEffect(/* … */);
        if (x8 == 0) goto B16;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B16;
        MultiLiveResultMemberScoreDetailPlayerCell.ShowEffect(/* … */);
        if (x8 == 0) goto B16;
        // cmp x9, #3
        if (ArmCondition.LO) goto B17;
        if (x0 == 0) goto B16;
        MultiLiveResultMemberScoreDetailPlayerCell.ShowEffect(/* … */);
        if (x8 == 0) goto B16;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B16;
        MultiLiveResultMemberScoreDetailPlayerCell.ShowEffect(/* … */);
        if (x8 == 0) goto B16;
        // cmp x9, #5
        if (ArmCondition.LO) goto B17;
        if (x0 == 0) goto B16;
        TailCall(Sekai.MultiLiveResultMemberScoreDetailPlayerCell.ShowEffect);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public UniTask StopMemorialAnimationsAsync()
    {
        // Async MoveNext: 1164 bytes, 80 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MultiLiveResultMemberScoreDetailPlayerCell.StopMemorialAnimationAsync x2
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
