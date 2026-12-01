// Sekai.BonusMissionDetailDialog
namespace Sekai;

class BonusMissionDetailDialog
{
    public BonusMissionDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void CreateReward(string purpose, int resourceBoxId, EventMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B10;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        BonusMissionDetailDialog.CreateRewardCell(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B9;

    B10:
        return;

    B11:
        TailCall(Sekai.BonusMissionDetailDialog.CreateRewardCell);

    B12:
        UnresolvedCall();
    }

    private void CreateRewardCell(MasterResourceBox box, EventMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #8
        if (ArmCondition.NE) goto B5;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsRewardSelectDialogCell.Setup);

    B5:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsThumbnailDialogCell.Setup);

    B7:
        UnresolvedCall();
    }

    private void CreateRewardCell(ResourceBoxDetail detail, EventMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #8
        if (ArmCondition.NE) goto B5;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsRewardSelectDialogCell.Setup);

    B5:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsThumbnailDialogCell.Setup);

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void SetTransition(EventMissionType missionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        // cmp w20, #5
        if (ArmCondition.GT) goto B32;
        // cmp w9, #4
        if (ArmCondition.LO) goto B4;
        // cmp w20, #5
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        return;

    B32:
        // cmp w20, #7
        if (ArmCondition.GT) goto B38;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B20;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B4;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B14:
        if (w8 == 0) goto B26;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);

    B37:
        return;

    B38:
        // cmp w20, #8
        if (ArmCondition.EQ) goto B37;
        // cmp w20, #9
        if (ArmCondition.NE) goto B12;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        return;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B28:
        UnresolvedCall();
    }

    public void Setup(EventMissionType missionType, int progress, int requirement1, int requirement2, string sentence, MasterMissionReward[] rewards, MasterEventMissionSelectableRewardModel[] selectableRewardModels, bool isShowTransitionButton = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x0 == 0) goto B22;
        // cmp w24, w25
        // cmp w24, #0
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B22;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B6:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B9:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        if (x24 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.HasPurchasedAnyColorfulPass(/* … */);
        if (x0 == 0) goto B22;
        // cmp w20, #8
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        // cmp w20, #8
        UnityEngine.GameObject.SetActive(/* … */);
        BonusMissionDetailDialog.SetupDialogMode(/* … */);
        if (w23 == 0) goto B19;
        BonusMissionDetailDialog.SetTransition(/* … */);

    B19:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupDialogMode(MasterMissionReward[] rewards, MasterEventMissionSelectableRewardModel[] selectableRewardModels, EventMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #8
        if (ArmCondition.NE) goto B9;
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B6:
        if (x0 == 0) goto B15;
        _ = MasterEventMissionSelectableRewardModel.ResourceBoxId;
        BonusMissionDetailDialog.CreateReward(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;
        goto B14;

    B9:
        if (x22 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        if (x8 == 0) goto B15;
        BonusMissionDetailDialog.CreateReward(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B12;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private bool get__isActiveTransition()
    {
        // cmp w8, #0
        return Result();
    }

}
