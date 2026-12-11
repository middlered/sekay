// Sekai.MultiLiveFinalConfirmationPlayerCell
namespace Sekai;

class MultiLiveFinalConfirmationPlayerCell
{
    public MultiLiveFinalConfirmationPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayMemorialAnimation()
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
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x20 == 0) goto B36;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x8, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x20, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B17:
        if (w8 == 0) goto B34;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);

    B23:
        return;

    B24:
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        if (x21 == 0) goto B36;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (x0 == 0) goto B36;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B36;
        CardMemorialImageCoverMoviePlayer.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B36:
        UnresolvedCall();
    }

    public void PlayScreenInTween(float delay)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B11;
        goto B19;

    B10:
        CallIndirect(x8);
        if (x8 == 0) goto B19;

    B11:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B19:
        UnresolvedCall();
    }

    public void PlayScreenOutTween(float delay)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B11;
        goto B19;

    B10:
        CallIndirect(x8);
        if (x8 == 0) goto B19;

    B11:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B19:
        UnresolvedCall();
    }

    public void SetPreparingReferenceTween(TweenBase reference)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void Setup(MultiLiveFinalConfirmationPlayerCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        MultiLive.PlayerInfo.PlayerEquals(/* … */);
        if (w0 == 0) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B39;

    B7:
        if (x0 == 0) goto B21;
        MultiLivePlayerCellCommonInfo.Setup(/* … */);

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B43;
        goto B31;

    B43:

    B31:
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B16;

    B41:
        MultiLiveFinalConfirmationPlayerCell.SetupSelectDifficulty(/* … */);
        goto B35;

    B15:
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B41;

    B16:
        if (x0 == 0) goto B21;
        UIPartsDifficultyReadyInfo.Hide(/* … */);
        if (x0 == 0) goto B21;
        UIPartsMultiLiveDifficulty.Hide(/* … */);

    B35:
        if (x0 == 0) goto B21;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x8 == 0) goto B48;
        return;

    B48:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    public override void SetupReady(bool isReady)
    {
        if ((w1 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B6;
        UIPartsDifficultyReadyInfo.Show(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B19:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Hide);

    B6:
        UnresolvedCall();
    }

    public void SetupSelectDifficulty(bool isSelected, string difficulty, string customScoreId = "", ScoreSelectType scoreSelectType = (ScoreSelectType)0, bool isMasterClient = true, PlayerStatus masterClientStatus = (PlayerStatus)0)
    {
        if (w1 == 0) goto B10;
        // cmp w4, #1
        if (ArmCondition.NE) goto B25;
        if ((w5 & (1UL << 0)) != 0) goto B25;
        // cmp w6, #6
        if (ArmCondition.NE) goto B34;
        if (x0 != 0) goto B33;
        goto B8;

    B10:
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Show(/* … */);
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Setup(/* … */);
        if (x0 == 0) goto B8;

    B23:
        TailCall(Sekai.UIPartsMultiLiveDifficulty.Hide);

    B25:
        if (x0 == 0) goto B8;

    B33:
        UIPartsDifficultyReadyInfo.Hide(/* … */);
        if (x0 == 0) goto B8;
        UIPartsMultiLiveDifficulty.Show(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.UIPartsMultiLiveDifficulty.SetViewDifficulty);

    B34:
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Show(/* … */);
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Setup(/* … */);
        if (x0 != 0) goto B23;

    B8:
        UnresolvedCall();
    }

    public override void ShowReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        System.String.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Show(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B21:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Hide);

    B8:
        UnresolvedCall();
    }

    public void ShowSelectDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsMultiLiveDifficulty.Show);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsMultiLiveDifficulty.Hide);

    B7:
        UnresolvedCall();
    }

    public UniTask StopMemorialAnimationAsync()
    {
        // Async MoveNext: 1188 bytes, 71 blocks, 30 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.DetachAndRestoreCover x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1200 bytes total.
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
