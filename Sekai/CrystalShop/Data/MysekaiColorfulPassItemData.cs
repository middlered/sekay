// Sekai.CrystalShop.Data.MysekaiColorfulPassItemData
namespace Sekai.CrystalShop.Data;

class MysekaiColorfulPassItemData
{
    public MysekaiColorfulPassItemData(UserMysekaiColorfulPass response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B100;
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

    B100:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B45;
        if (w8 == 0) goto B104;
        if (x23 != 0) goto B107;
        goto B7;

    B104:
        UnresolvedCall();
        if (x23 != 0) goto B107;

    B7:
        if (w9 != 0) goto B106;
        UnresolvedCall();

    B106:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B107:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B45;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B19;
        if (x23 != 0) goto B110;

    B19:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();
        if (x23 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B117;

    B113:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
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
        if (ArmCondition.LT) goto B113;

    B117:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        goto B99;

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
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B99:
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
