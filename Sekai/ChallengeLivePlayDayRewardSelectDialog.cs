// Sekai.ChallengeLivePlayDayRewardSelectDialog
namespace Sekai;

class ChallengeLivePlayDayRewardSelectDialog
{
    public ChallengeLivePlayDayRewardSelectDialog()
    {
        TailCall(Sekai.RewardSelectDialog..ctor);
    }

    private void OnSelectItem(MasterResourceBox box, MasterChallengeLivePlayDayReward reward)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        RewardSelectConfirmDialog.Setup(/* … */);
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(bool isItemSelectMode, int cellCount, int stampNeedCount, MasterChallengeLivePlayDayReward[] rewards, Action<MasterChallengeLivePlayDayReward> onItemSelect)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        RewardSelectDialog.SetupSetting(/* … */);
        if (w9 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x23 != 0) goto B10;
        goto B20;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B20;

    B10:
        CallIndirect(x9);
        UnresolvedCall();
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.HS) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        UIPartsRewardSelectDialogCell.Setup(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B13;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

}
