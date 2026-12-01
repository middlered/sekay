// Sekai.CrystalShop.Data.CrystalShopItemData
namespace Sekai.CrystalShop.Data;

class CrystalShopItemData
{
    public CrystalShopItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 3, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B370;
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

    B370:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B97;
        if (w8 == 0) goto B290;
        if (x23 != 0) goto B292;
        goto B7;

    B290:
        UnresolvedCall();
        if (x23 != 0) goto B292;

    B7:
        if (w9 != 0) goto B291;
        UnresolvedCall();

    B291:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B292:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B373;
        if (x23 != 0) goto B376;
        goto B374;

    B373:
        UnresolvedCall();
        if (x23 != 0) goto B376;

    B374:
        if (w9 != 0) goto B375;
        UnresolvedCall();

    B375:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B376:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B378;
        UnresolvedCall();

    B378:
        if (x23 != 0) goto B299;
        if (w9 != 0) goto B380;
        UnresolvedCall();

    B380:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B299:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B301:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B187;
        if ((w9 & (1UL << 0)) != 0) goto B246;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B381;

    B246:
        if ((w9 & (1UL << 0)) != 0) goto B381;

    B30:
        UnresolvedCall();

    B381:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B346;
        if (x0 == 0) goto B347;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B345;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B382;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B301;

    B382:
        if (x25 == 0) goto B87;
        // cmp w8, #1
        if (ArmCondition.NE) goto B383;
        // cmp w8, #2
        if (ArmCondition.NE) goto B383;
        if (w8 == 0) goto B301;

    B383:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B102;
        UnresolvedCall();
        if (x27 == 0) goto B45;
        if (x24 != 0) goto B387;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B350;

    B387:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B388:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x27 == 0) goto B342;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x28 == 0) goto B344;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B343;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B388;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B393;
        UnresolvedCall();
        goto B394;

    B393:

    B394:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B331;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B351;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B331;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B331;
        goto B400;

    B399:
        // cmp w23, w8
        if (ArmCondition.GE) goto B331;

    B400:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x28 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x27 == 0) goto B89;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B399;
        if (x0 == 0) goto B90;
        UnresolvedCall();
        goto B399;

    B331:
        // cmp w8, #1
        if (ArmCondition.NE) goto B405;
        // cmp x8, #0

    B405:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B348;
        if (x0 == 0) goto B349;
        UnresolvedCall();
        goto B301;

    B187:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B337:
        if (x8 == 0) goto B341;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B341;
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        if (x8 == 0) goto B97;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B97;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B84;
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B341;

    B84:
        if (x0 == 0) goto B97;
        UnresolvedCall();

    B341:
        return Result();

    B342:
        UnresolvedCall();
        goto B104;

    B343:
        UnresolvedCall();
        goto B104;

    B344:
        UnresolvedCall();
        goto B104;

    B345:
        UnresolvedCall();
        goto B104;

    B346:
        UnresolvedCall();
        goto B104;

    B347:
        UnresolvedCall();
        goto B104;

    B87:
        UnresolvedCall();
        goto B104;

    B88:
        UnresolvedCall();
        goto B104;

    B89:
        UnresolvedCall();
        goto B104;

    B90:
        UnresolvedCall();
        goto B104;

    B97:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        goto B104;

    B102:
        UnresolvedCall();
        goto B104;

    B348:
        UnresolvedCall();
        goto B104;

    B349:
        UnresolvedCall();
        goto B104;

    B350:
        UnresolvedCall();
        goto B104;

    B351:
        UnresolvedCall();
        goto B104;

    B103:
        UnresolvedCall();

    B104:
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;
        goto B285;

    B285:
        // cmp w1, #1
        if (ArmCondition.NE) goto B287;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B337;
        UnresolvedCall();

    B287:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
