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

    B31:
        // cmp x20, w9, sxtw
        if (ArmCondition.GE) goto B32;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp x20, #0
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x8 != 0) goto B31;

    B8:
        UnresolvedCall();

    B32:
        // cmp w9, #1
        if (ArmCondition.LT) goto B28;
        goto B35;

    B34:
        UnresolvedCall();
        // cmp x8, #4
        if (ArmCondition.EQ) goto B28;

    B35:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        // cmp x26, x9
        if (ArmCondition.GE) goto B23;
        if (x9 == 0) goto B8;
        // cmp x26, x10
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        PaidVirtualLiveUtility.IsSoldOutShopItem(/* … */);
        if (x23 == 0) goto B8;
        // cmp x26, x27
        SelectPaidVirtualLiveShopItemCell.Setup(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 != 0) goto B34;
        goto B8;

    B23:
        if (x8 == 0) goto B8;
        // cmp x26, x9
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x8, #4
        if (ArmCondition.NE) goto B35;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void Setup(LiveArchiveShopListItemViewData data)
    {
        // Generated implementations: 3, 228 bytes total.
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
        if (w8 == 0) goto B23;
        if (x1 != 0) goto B25;
        goto B10;

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B10:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x1 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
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
