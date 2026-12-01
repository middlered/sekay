// Sekai.CrystalShop.Data.MysekaiColorfulPassItemData
namespace Sekai.CrystalShop.Data;

class MysekaiColorfulPassItemData
{
    public MysekaiColorfulPassItemData(UserMysekaiColorfulPass response)
    {
        CallConstructor<CrystalShop.Data.ShopBaseItemData>(/* … */);
        TailCall(Unresolved);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B121;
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

    B121:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B45;
        if (w8 == 0) goto B140;
        if (x1 == 0) goto B7;

    B124:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B32;

    B11:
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
        if (x23 == 0) goto B45;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B19;
        if (x23 != 0) goto B127;

    B19:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B45;
        UnresolvedCall();
        if (x23 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B135;

    B130:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x24 == 0) goto B45;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B130;

    B135:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x23 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x1 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        goto B99;

    B140:
        UnresolvedCall();
        if (x1 != 0) goto B124;

    B7:
        if (w9 != 0) goto B141;
        UnresolvedCall();

    B141:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B11;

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
        if (w8 != 0) goto B143;
        UnresolvedCall();

    B143:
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
