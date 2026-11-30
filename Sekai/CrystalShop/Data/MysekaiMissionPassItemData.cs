// Sekai.CrystalShop.Data.MysekaiMissionPassItemData
namespace Sekai.CrystalShop.Data;

class MysekaiMissionPassItemData
{
    public MysekaiMissionPassItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 1, 48 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B55;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B55;
        if (w8 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterLiveMissionPath(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B49;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x26 == 0) goto B28;
        // cmp w8, #4
        if (ArmCondition.NE) goto B28;
        if (x27 == 0) goto B53;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        goto B13;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        goto B43;

    B35:
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B37:
        if (w8 == 0) goto B46;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B43:
        return Result();

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B48:
        UnresolvedCall();
        goto B54;

    B49:
        UnresolvedCall();
        goto B54;

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
