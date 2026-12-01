// Sekai.CrystalShop.Data.CrystalShopItemData
namespace Sekai.CrystalShop.Data;

class CrystalShopItemData
{
    public CrystalShopItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 3, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B473;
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

    B473:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B97;
        if (w8 == 0) goto B475;
        if (x1 != 0) goto B477;
        goto B7;

    B475:
        UnresolvedCall();
        if (x1 != 0) goto B477;

    B7:
        if (w9 != 0) goto B476;
        UnresolvedCall();

    B476:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B477:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B479;
        if (x1 != 0) goto B481;
        goto B412;

    B479:
        UnresolvedCall();
        if (x1 != 0) goto B481;

    B412:
        if (w9 != 0) goto B480;
        UnresolvedCall();

    B480:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B481:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B482;
        UnresolvedCall();

    B482:
        if (x1 != 0) goto B484;
        if (w9 != 0) goto B483;
        UnresolvedCall();

    B483:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B484:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B486:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B187;
        if ((w9 & (1UL << 0)) != 0) goto B246;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B488;

    B246:
        if ((w9 & (1UL << 0)) != 0) goto B488;

    B30:
        UnresolvedCall();

    B488:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B454;
        if (x0 == 0) goto B455;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B489;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B486;

    B489:
        if (x20 == 0) goto B456;
        // cmp w8, #1
        if (ArmCondition.NE) goto B490;
        // cmp w8, #2
        if (ArmCondition.NE) goto B490;
        if (w8 == 0) goto B486;

    B490:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B492;
        UnresolvedCall();
        UnresolvedCall();

    B492:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B460;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;
        if (x22 != 0) goto B425;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B425:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B495:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B87;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B89;
        UnresolvedCall();
        // cmp w27, w8
        if (ArmCondition.LT) goto B495;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B500;
        UnresolvedCall();
        goto B434;

    B500:

    B434:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B511;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B102;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B511;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B511;
        goto B506;

    B505:
        // cmp w27, w8
        if (ArmCondition.GE) goto B511;

    B506:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B458;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B457;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B505;
        if (x0 == 0) goto B459;
        UnresolvedCall();
        goto B505;

    B511:
        // cmp w8, #1
        if (ArmCondition.NE) goto B512;
        // cmp x8, #0

    B512:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B514;
        UnresolvedCall();
        UnresolvedCall();

    B514:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B461;
        if (x0 == 0) goto B462;
        UnresolvedCall();
        goto B486;

    B187:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B446:
        if (x8 == 0) goto B520;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B520;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B518;
        UnresolvedCall();
        UnresolvedCall();

    B518:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B97;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B84;
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B520;

    B84:
        if (x0 == 0) goto B97;
        UnresolvedCall();

    B520:
        return Result();

    B87:
        UnresolvedCall();
        goto B521;

    B88:
        UnresolvedCall();
        goto B521;

    B89:
        UnresolvedCall();
        goto B521;

    B90:
        UnresolvedCall();
        goto B521;

    B454:
        UnresolvedCall();
        goto B521;

    B455:
        UnresolvedCall();
        goto B521;

    B456:
        UnresolvedCall();
        goto B521;

    B457:
        UnresolvedCall();
        goto B521;

    B458:
        UnresolvedCall();
        goto B521;

    B459:
        UnresolvedCall();
        goto B521;

    B97:
        UnresolvedCall();

    B460:
        UnresolvedCall();
        goto B521;

    B461:
        UnresolvedCall();
        goto B521;

    B462:
        UnresolvedCall();
        goto B521;

    B101:
        UnresolvedCall();
        goto B521;

    B102:
        UnresolvedCall();
        goto B521;

    B103:
        UnresolvedCall();

    B521:
        goto B527;
        goto B528;
        goto B528;
        goto B527;
        goto B527;
        goto B527;
        goto B285;
        goto B528;
        goto B285;
        goto B528;
        goto B285;
        goto B528;
        goto B285;
        goto B528;
        goto B285;
        goto B285;
        goto B529;
        goto B285;
        goto B285;
        goto B527;
        goto B528;
        goto B285;
        goto B528;
        goto B527;
        goto B527;
        goto B528;
        goto B285;
        goto B528;
        goto B527;
        goto B527;

    B527:
        goto B285;
        goto B285;
        goto B528;
        goto B528;
        goto B285;
        goto B528;
        goto B285;
        goto B285;
        goto B285;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B285;
        goto B528;
        goto B528;

    B528:

    B529:

    B285:
        // cmp w1, #1
        if (ArmCondition.NE) goto B287;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B446;
        UnresolvedCall();

    B287:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
