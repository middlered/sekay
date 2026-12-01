// Sekai.BonusMissionRewardSelectDialog
namespace Sekai;

class BonusMissionRewardSelectDialog
{
    public BonusMissionRewardSelectDialog()
    {
        TailCall(Sekai.RewardSelectDialog..ctor);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x2);
    }

    private void OnSelectItem(MasterResourceBox box, MasterEventMissionSelectableRewardModel reward)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        RewardSelectConfirmDialog.Setup(/* … */);
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(bool isNotReceived, MasterEventMissionSelectableRewardModel[] rewards, Action<MasterEventMissionSelectableRewardModel> onItemSelect)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        if (x19 == 0) goto B24;
        if (x20 == 0) goto B24;
        // cmp w22, #0
        RewardSelectDialog.SetupSetting(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        // cmp w22, #0
        UnityEngine.RectOffset.set_top(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B14;
        goto B13;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B25;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = MasterEventMissionSelectableRewardModel.ResourceBoxId;
        if (x22 == 0) goto B24;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B24;
        UIPartsRewardSelectDialogCell.Setup(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B17;

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

}
