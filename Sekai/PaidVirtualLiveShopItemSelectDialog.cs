// Sekai.PaidVirtualLiveShopItemSelectDialog
namespace Sekai;

class PaidVirtualLiveShopItemSelectDialog
{
    public PaidVirtualLiveShopItemSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void SetCellData()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;

    B4:
        // cmp x20, w26, sxtw
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp x20, #0
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        // cmp w26, #1
        if (ArmCondition.LT) goto B28;
        goto B12;

    B11:
        UnresolvedCall();
        // cmp x26, x20
        if (ArmCondition.EQ) goto B28;

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        // cmp x20, x9
        if (ArmCondition.GE) goto B23;
        if (x9 == 0) goto B8;
        // cmp x20, x10
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        PaidVirtualLiveUtility.IsSoldOutShopItem(/* … */);
        if (x24 == 0) goto B8;
        // cmp x20, x27
        SelectPaidVirtualLiveShopItemCell.Setup(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 != 0) goto B11;
        goto B8;

    B23:
        if (x8 == 0) goto B8;
        // cmp x20, x9
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x26, x20
        if (ArmCondition.NE) goto B12;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void Setup(LiveArchiveShopListItemViewData data)
    {
        // Generated implementations: 3, 232 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B21;
        MasterDataManager.GetMasterPaidVirtualLiveShopItemGroup(/* … */);
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        PaidVirtualLiveShopItemSelectDialog.SetCellData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    private void UpdateToggle(int value)
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        // cmp w21, w20
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

}
