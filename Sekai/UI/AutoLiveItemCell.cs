// Sekai.UI.AutoLiveItemCell
namespace Sekai.UI;

class AutoLiveItemCell
{
    public AutoLiveItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void CleanUpThumbnailCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnClickCell()
    {
        if (x8 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void Setup(ConsecutiveAutoLiveSettingDialog.ViewData boostItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.AutoLiveItemCell.CleanUpThumbnailCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterBoostItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B14;
        // cmp w20, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B12;
        return;

    B12:
        if (x0 == 0) goto B14;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetupCrystal()
    {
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
        UI.AutoLiveItemCell.CleanUpThumbnailCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = UserDataManager.CurrentTotalJewel;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = UserDataManager.CurrentTotalJewel;
        if (x21 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w20, w21
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        // cmp w20, w21
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, w21
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B16;
        UIPartsCheckBox.set_Check(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public bool get_IsCheck()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsCrystal()
    {
        return Result();
    }

    public MasterBoostItem get_Master()
    {
        return Result();
    }

    public void set_IsCheck(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B5:
        UnresolvedCall();
    }

}
