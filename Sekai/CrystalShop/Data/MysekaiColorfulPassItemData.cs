// Sekai.CrystalShop.Data.MysekaiColorfulPassItemData
namespace Sekai.CrystalShop.Data;

class MysekaiColorfulPassItemData
{
    public MysekaiColorfulPassItemData(UserMysekaiColorfulPass response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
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
        if (x26 == 0) goto B45;
        if (w8 == 0) goto B6;
        if (x23 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B45;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B19;
        if (x21 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x26 == 0) goto B45;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B23;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        goto B40;

    B32:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B34:
        if (w8 == 0) goto B43;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B40:
        return Result();

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B45:
        UnresolvedCall();
    }

}
