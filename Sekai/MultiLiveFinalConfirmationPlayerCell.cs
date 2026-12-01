// Sekai.MultiLiveFinalConfirmationPlayerCell
namespace Sekai;

class MultiLiveFinalConfirmationPlayerCell
{
    public MultiLiveFinalConfirmationPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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
        if (x8 == 0) goto B11;
        goto B31;

    B11:

    B31:
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B32;

    B41:
        MultiLiveFinalConfirmationPlayerCell.SetupSelectDifficulty(/* … */);
        goto B35;

    B15:
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B41;

    B32:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UIPartsMultiLiveDifficulty.Hide(/* … */);

    B35:
        if (x0 == 0) goto B21;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public override void SetupReady(bool isReady)
    {
        if ((w1 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B12:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetupSelectDifficulty(bool isSelected, string difficulty, string customScoreId = "", ScoreSelectType scoreSelectType = (ScoreSelectType)0, bool isMasterClient = true, PlayerStatus masterClientStatus = (PlayerStatus)0)
    {
        if (w1 == 0) goto B20;
        // cmp w4, #1
        if (ArmCondition.NE) goto B24;
        if ((w5 & (1UL << 0)) != 0) goto B24;
        // cmp w6, #6
        if (ArmCondition.NE) goto B12;
        if (x8 != 0) goto B25;
        goto B8;

    B20:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Setup(/* … */);
        if (x0 == 0) goto B8;

    B23:
        TailCall(Sekai.UIPartsMultiLiveDifficulty.Hide);

    B24:
        if (x8 == 0) goto B8;

    B25:
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UIPartsMultiLiveDifficulty.Show(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.UIPartsMultiLiveDifficulty.SetViewDifficulty);

    B12:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UIPartsDifficultyReadyInfo.Setup(/* … */);
        if (x0 != 0) goto B23;

    B8:
        UnresolvedCall();
    }

    public override void ShowReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B14:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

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

}
