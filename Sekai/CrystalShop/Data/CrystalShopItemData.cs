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
        if ((w8 & (1UL << 0)) != 0) goto B408;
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

    B408:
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
        if (w8 == 0) goto B411;
        if (x21 != 0) goto B414;
        goto B412;

    B411:
        UnresolvedCall();
        if (x21 != 0) goto B414;

    B412:
        if (w9 != 0) goto B413;
        UnresolvedCall();

    B413:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B414:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B416;
        UnresolvedCall();

    B416:
        if (x21 != 0) goto B299;
        if (w9 != 0) goto B418;
        UnresolvedCall();

    B418:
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
        goto B419;

    B246:
        if ((w9 & (1UL << 0)) != 0) goto B419;

    B30:
        UnresolvedCall();

    B419:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B87;
        if (x0 == 0) goto B88;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B347;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B420;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B301;

    B420:
        if (x19 == 0) goto B89;
        // cmp w8, #1
        if (ArmCondition.NE) goto B421;
        // cmp w8, #2
        if (ArmCondition.NE) goto B421;
        if (w8 == 0) goto B301;

    B421:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B460;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B461;
        UnresolvedCall();
        if (x25 == 0) goto B45;
        if (x25 != 0) goto B425;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B350;

    B425:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B426:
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
        if (ArmCondition.LT) goto B426;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B433;
        UnresolvedCall();
        goto B434;

    B433:

    B434:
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
        goto B440;

    B439:
        // cmp w19, w8
        if (ArmCondition.GE) goto B331;

    B440:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x25 == 0) goto B457;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B90;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x20 == 0) goto B454;
        UnresolvedCall();
        if (x8 == 0) goto B456;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (x1 == 0) goto B455;
        if ((w0 & (1UL << 0)) == 0) goto B439;
        if (x8 == 0) goto B459;
        if (x0 == 0) goto B458;
        UnresolvedCall();
        goto B439;

    B331:
        // cmp w8, #1
        if (ArmCondition.NE) goto B449;
        // cmp x8, #0

    B449:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x24 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        if (x0 == 0) goto B102;
        UnresolvedCall();
        if (x1 == 0) goto B462;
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

    B454:
        UnresolvedCall();
        goto B104;

    B455:
        UnresolvedCall();
        goto B104;

    B456:
        UnresolvedCall();
        goto B104;

    B457:
        UnresolvedCall();
        goto B104;

    B458:
        UnresolvedCall();
        goto B104;

    B459:
        UnresolvedCall();
        goto B104;

    B97:
        UnresolvedCall();

    B460:
        UnresolvedCall();
        goto B104;

    B461:
        UnresolvedCall();
        goto B104;

    B462:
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
