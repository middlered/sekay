// Sekai.CrystalShop.Data.MysekaiColorfulPassItemData
namespace Sekai.CrystalShop.Data;

class MysekaiColorfulPassItemData
{
    public MysekaiColorfulPassItemData(UserMysekaiColorfulPass response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B145;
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

    B145:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B45;
        if (w8 == 0) goto B149;
        if (x23 != 0) goto B152;
        goto B7;

    B149:
        UnresolvedCall();
        if (x23 != 0) goto B152;

    B7:
        if (w9 != 0) goto B151;
        UnresolvedCall();

    B151:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B152:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();
        UnresolvedCall();

    B155:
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
        if (x21 != 0) goto B157;

    B19:
        UnresolvedCall();

    B157:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B164;

    B160:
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
        if (ArmCondition.LT) goto B160;

    B164:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();

    B166:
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
        goto B171;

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
        if (w8 != 0) goto B170;
        UnresolvedCall();

    B170:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B171:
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
