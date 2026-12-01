// Sekai.CrystalShop.Data.CrystalShopItemData
namespace Sekai.CrystalShop.Data;

class CrystalShopItemData
{
    public CrystalShopItemData()
    {
        TailCall(Sekai.CrystalShop.Data.ShopBaseItemData..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 3, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B288;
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

    B288:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B97;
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
        if (w8 == 0) goto B294;
        if (x21 != 0) goto B296;
        goto B235;

    B294:
        UnresolvedCall();
        if (x21 != 0) goto B296;

    B235:
        if (w9 != 0) goto B295;
        UnresolvedCall();

    B295:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B296:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B297;
        UnresolvedCall();

    B297:
        if (x21 != 0) goto B299;
        if (w9 != 0) goto B298;
        UnresolvedCall();

    B298:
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
        goto B303;

    B246:
        if ((w9 & (1UL << 0)) != 0) goto B303;

    B30:
        UnresolvedCall();

    B303:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B87;
        if (x0 == 0) goto B88;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B347;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B304;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B301;

    B304:
        if (x19 == 0) goto B89;
        // cmp w8, #1
        if (ArmCondition.NE) goto B305;
        // cmp w8, #2
        if (ArmCondition.NE) goto B305;
        if (w8 == 0) goto B301;

    B305:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B98;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B99;
        UnresolvedCall();
        if (x25 == 0) goto B45;
        if (x25 != 0) goto B46;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B350;

    B46:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B309:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x24 == 0) goto B345;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x26 == 0) goto B343;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B344;
        if (x0 == 0) goto B346;
        UnresolvedCall();
        if (x8 == 0) goto B342;
        // cmp w19, w8
        if (ArmCondition.LT) goto B309;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B316;
        UnresolvedCall();
        goto B260;

    B316:

    B260:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B331;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x25 == 0) goto B351;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B331;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x28 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B331;
        goto B322;

    B321:
        // cmp w19, w8
        if (ArmCondition.GE) goto B331;

    B322:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x25 == 0) goto B94;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B90;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x20 == 0) goto B91;
        UnresolvedCall();
        if (x8 == 0) goto B93;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (x1 == 0) goto B92;
        if ((w0 & (1UL << 0)) == 0) goto B321;
        if (x8 == 0) goto B96;
        if (x0 == 0) goto B95;
        UnresolvedCall();
        goto B321;

    B331:
        // cmp w8, #1
        if (ArmCondition.NE) goto B332;
        // cmp x8, #0

    B332:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x24 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        if (x0 == 0) goto B102;
        UnresolvedCall();
        if (x1 == 0) goto B100;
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

    B91:
        UnresolvedCall();
        goto B104;

    B92:
        UnresolvedCall();
        goto B104;

    B93:
        UnresolvedCall();
        goto B104;

    B94:
        UnresolvedCall();
        goto B104;

    B95:
        UnresolvedCall();
        goto B104;

    B96:
        UnresolvedCall();
        goto B104;

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();
        goto B104;

    B99:
        UnresolvedCall();
        goto B104;

    B100:
        UnresolvedCall();
        goto B104;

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
        if (x20 == 0) goto B337;
        UnresolvedCall();

    B287:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
