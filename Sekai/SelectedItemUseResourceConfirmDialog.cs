// Sekai.SelectedItemUseResourceConfirmDialog
namespace Sekai;

class SelectedItemUseResourceConfirmDialog
{
    public SelectedItemUseResourceConfirmDialog()
    {
        TailCall(Sekai.UseCurrencyDialog..ctor);
    }

    protected override string GetAppealText(int gachaBonusBorderPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override bool GetEnableExecuteGachaBehavior(bool useJewel)
    {
        GachaUtility.EnableGachaBonusRewardSelectItem(/* … */);
        // cmp w8, #0
        return Result();
    }

    protected override bool GetIsReachSelectedBonusWithoutPaidOption()
    {
        TailCall(Sekai.GachaUtility.EnableGachaBonusRewardSelectItem);
    }

    protected override bool GetIsSelected()
    {
        _ = UseCurrencyDialog.LocalSettings;
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        ApplicationLocalSettings.GetGachaBonusSelectedItemId(/* … */);
        // cmp w0, #0
        return Result();

    B3:
        UnresolvedCall();
    }

    protected override MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusReward()
    {
        TailCall(Sekai.GachaUtility.GetNextGachaBonusRewardSelectItem);
    }

    protected override void SetupSelectedThumbnail()
    {
        // Generated implementations: 1, 40 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = UseCurrencyDialog.LocalSettings;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        ApplicationLocalSettings.GetGachaBonusSelectedItemId(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterGachaBonusRewardItemGroupsByGroupId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B35;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B36;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B16:
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B34;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        goto B34;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B32:
        if (x20 == 0) goto B35;
        UIPartsThumbnail.Stretch(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

}
