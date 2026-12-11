// Sekai.Result.ExpReward
namespace Sekai.Result;

class ExpReward
{
    public ExpReward()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    private ValueTuple<int, int> GetAfterBondsLevelAndExp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        if (w8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCard(/* … */);
        if (x8 == 0) goto B19;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B19;
        goto B18;

    B12:
        if (x20 == 0) goto B19;
        if (x21 == 0) goto B19;
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 == 0) goto B17;
        BondsUtility.GetUserBond(/* … */);
        if (x0 == 0) goto B17;
        goto B18;

    B17:

    B18:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        return;
    }

    private UniTask PlayBondGaugeAnimationAsync(CancellationToken token)
    {
        // Async MoveNext: 1280 bytes, 73 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.AnimatorExtensions.GetAnimationClipLength x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x1
        // Async call: Sekai.UIPartsGaugeExp.SetupAsync x1
        // Async call: Sekai.UIPartsGaugeExp.EaseInfo..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1292 bytes total.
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

    private void PlayBondsRankUpAnimation(int nextLevel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Animator.Play(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B8;
        UIPartsBalloon.set_Enable(/* … */);

    B5:
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask PlayEndAnimation(CancellationToken token)
    {
        // Async MoveNext: 612 bytes, 27 blocks, 10 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.ExpReward.StopMemorialMoviesAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 624 bytes total.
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
        // Async MoveNext: 1860 bytes, 98 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.op_Implicit x1
        // Async call: Sekai.Extensions.AnimatorExtensions.GetAnimationClipLength x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.DeckCardExpCell.PlayMemorialMovie x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1872 bytes total.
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

    public void SetData(ExpReward.Data data)
    {
        // Generated implementations: 4, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B145;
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
        UnresolvedCall();
        UnresolvedCall();

    B145:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B130;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B130;
        if (x0 == 0) goto B130;
        MasterDataManager.GetMasterBoost(/* … */);
        if (x0 == 0) goto B130;
        if (x8 == 0) goto B130;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B130;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B132;

    B12:
        if (w8 == 0) goto B131;
        UnresolvedCall();
        if (x22 == 0) goto B130;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 != 0) goto B18;
        goto B130;

    B16:
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B130;

    B18:
        UnresolvedCall();
        if (x25 == 0) goto B130;
        if (x0 == 0) goto B130;
        if (w8 == 0) goto B131;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B131;
        // cmp w8, #2
        if (ArmCondition.LS) goto B131;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B131;
        // cmp w8, #4
        if (ArmCondition.LS) goto B131;
        if (x9 == 0) goto B130;
        if (x10 == 0) goto B130;
        // cmp x10, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B29;
        goto B56;

    B29:
        goto B136;

    B30:
        DeckCardViewBase.UpdateLeaderDisplay(/* … */);

    B135:
        // cmp x24, x8
        if (ArmCondition.GE) goto B55;

    B136:
        if (w8 == 0) goto B45;
        if (x0 == 0) goto B130;
        Result.ExpReward.Data.TryGetDeckExpResultByIndex(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x8 == 0) goto B130;
        // cmp x23, x9
        if (ArmCondition.HS) goto B131;
        // cmp x23, x9
        if (ArmCondition.HS) goto B131;
        if (x9 == 0) goto B130;
        if (x0 == 0) goto B130;
        Result.DeckCardExpCell.Setup(/* … */);
        if (x8 == 0) goto B130;
        // cmp x23, x9
        if (ArmCondition.HS) goto B131;
        if (x8 == 0) goto B130;
        if (x0 != 0) goto B30;
        goto B130;

    B45:
        if (x8 == 0) goto B130;
        // cmp x23, x9
        if (ArmCondition.HS) goto B131;
        if (x0 == 0) goto B130;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B135;

    B50:
        if (x8 == 0) goto B130;
        // cmp x23, x9
        if (ArmCondition.HS) goto B131;
        if (x0 == 0) goto B130;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B130;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B135;

    B55:
        if (x9 == 0) goto B130;

    B56:
        if (x10 == 0) goto B130;
        // cmp w8, #1
        if (ArmCondition.LT) goto B62;

    B59:
        if (x11 == 0) goto B130;
        if (x11 == 0) goto B130;
        if (ArmCondition.NE) goto B59;

    B62:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B130;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B130;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B130;
        MasterDataManager.GetMasterCard(/* … */);
        Result.ExpReward.SetupBondsLeaderIcon(/* … */);
        if (x22 == 0) goto B69;
        if (x23 == 0) goto B70;

    B67:
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 != 0) goto B71;
        goto B130;

    B69:
        if (x23 != 0) goto B67;

    B70:
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 == 0) goto B130;

    B71:
        // cmp x24, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B130;
        // cmp x24, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B130;
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        if (x0 == 0) goto B130;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x25 == 0) goto B130;
        goto B79;

    B77:
        if (x0 == 0) goto B130;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x25 == 0) goto B130;

    B79:
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x24 == 0) goto B128;
        if (x8 == 0) goto B130;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B147;
        BondsUtility.GetUserBond(/* … */);
        if (x0 == 0) goto B96;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B130;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B130;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B130;
        goto B100;

    B147:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B130;
        if (x10 == 0) goto B130;
        // cmp w8, #1
        if (ArmCondition.LT) goto B101;
        goto B92;

    B91:
        if (ArmCondition.EQ) goto B102;

    B92:
        if (x12 == 0) goto B130;
        if (x14 == 0) goto B130;
        // cmp w15, w14
        if (ArmCondition.GE) goto B91;
        goto B91;

    B96:
        if (x22 == 0) goto B130;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B130;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B130;

    B100:
        UIPartsGaugeExp.Setup(/* … */);
        goto B128;

    B101:

    B102:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B130;
        if (x23 == 0) goto B130;
        if (x0 == 0) goto B130;
        MasterDataManager.GetMasterBonds(/* … */);
        if (x24 == 0) goto B130;
        UnresolvedCall();
        if (x8 == 0) goto B130;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B130;
        if (x8 == 0) goto B130;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B130;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B130;
        if (x8 == 0) goto B130;
        if (x0 == 0) goto B130;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B130;
        // cmp w23, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w23, #1
        if (ArmCondition.LT) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B130;
        if (x0 == 0) goto B118;
        UnresolvedCall();
        if (x0 == 0) goto B132;

    B118:
        if (w8 == 0) goto B131;
        UnresolvedCall();
        if (x21 == 0) goto B130;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B130;
        if (x8 == 0) goto B130;
        if (x0 == 0) goto B130;
        UIPartsGaugeExp.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 != 0) goto B127;
        goto B130;

    B125:
        if (x0 == 0) goto B130;
        UIPartsGaugeExp.SetMaxLevelView(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B130;

    B127:
        // cmp x0, #0
        UI.CustomTextMesh.SetText(/* … */);

    B128:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B130;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B130:
        UnresolvedCall();

    B131:
        UnresolvedCall();

    B132:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupBondsLeaderIcon(MasterCard leaderCard, MasterCard subLeaderCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B19;
        if (x22 == 0) goto B19;
        _ = MasterGameCharacter.SupportUnitType;
        _ = MasterCharacter2D.UnitType;
        if (x21 == 0) goto B19;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x20 == 0) goto B17;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B19;
        if (x21 == 0) goto B19;
        _ = MasterGameCharacter.SupportUnitType;
        if (x19 == 0) goto B19;
        TailCall(Sekai.UIPartsCharacterIcon.Setup);

    B15:
        if (x0 == 0) goto B19;
        UIPartsCharacterIcon.Empty(/* … */);
        if (x20 != 0) goto B9;

    B17:
        if (x0 == 0) goto B19;
        TailCall(Sekai.UIPartsCharacterIcon.Empty);

    B19:
        UnresolvedCall();
    }

    private UniTask StopMemorialMoviesAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Result.ExpReward.DeckCardExpCells;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x19 == 0) goto B13;

    B6:
        if (x0 == 0) goto B14;
        Result.DeckCardExpCell.StopMemorialMovieAsync(/* … */);
        // cmp w23, w8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Cysharp.Threading.Tasks.UniTask.WhenAll);

    B12:
        UnresolvedCall();

    B13:
        if (x0 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        Result.DeckCardExpCell.StopMemorialMovieAsync(/* … */);
        UnresolvedCall();
    }

    public DeckCardExpCell[] get_DeckCardExpCells()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

}
