// Sekai.CrystalShop.Data.ValueShopItemData
namespace Sekai.CrystalShop.Data;

class ValueShopItemData
{
    public ValueShopItemData()
    {
        TailCall(Sekai.CrystalShop.Data.ShopBaseItemData..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 3, 80 bytes total.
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
        if (x27 == 0) goto B446;
        if (w8 != 0) goto B382;
        UnresolvedCall();

    B382:
        if (x23 != 0) goto B384;
        if (w9 != 0) goto B383;
        UnresolvedCall();

    B383:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B384:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B386;
        if (x25 != 0) goto B388;
        goto B13;

    B386:
        UnresolvedCall();
        if (x25 != 0) goto B388;

    B13:
        if (w9 != 0) goto B387;
        UnresolvedCall();

    B387:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B388:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B391;
        if (x24 == 0) goto B298;

    B390:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B300;
        goto B446;

    B391:
        UnresolvedCall();
        if (x24 != 0) goto B390;

    B298:
        if (w9 != 0) goto B299;
        UnresolvedCall();

    B299:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B446;

    B300:
        if (x9 == 0) goto B301;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B301:
        UnresolvedCall();
        goto B302;

    B29:

    B302:
        CallIndirect(x9);
        if (x0 == 0) goto B131;
        goto B33;

    B392:
        if (x24 == 0) goto B131;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B396;
        if (x24 == 0) goto B134;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B394;

    B46:

    B394:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B133;
        if (x0 == 0) goto B135;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B132;
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (w8 == 0) goto B55;
        if (x20 == 0) goto B141;
        UnresolvedCall();
        goto B392;

    B55:
        if (x22 == 0) goto B139;
        UnresolvedCall();
        goto B392;

    B396:
        if (x25 == 0) goto B397;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);

    B397:
        if (x24 != 0) goto B447;
        if (x22 == 0) goto B446;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        if ((w9 & (1UL << 0)) != 0) goto B310;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B310:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B137;
        if (x0 == 0) goto B138;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B136;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B399;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B68;

    B399:
        if (x27 == 0) goto B140;
        // cmp w8, #1
        if (ArmCondition.NE) goto B83;
        // cmp w8, #2
        if (ArmCondition.NE) goto B83;
        if (w8 == 0) goto B68;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B401;
        UnresolvedCall();
        UnresolvedCall();

    B401:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B435;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B436;
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x24 == 0) goto B437;
        if (x23 == 0) goto B438;
        // cmp w8, #1
        if (ArmCondition.LT) goto B96;
        goto B406;

    B405:
        // cmp w21, w8
        if (ArmCondition.GE) goto B96;

    B406:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x28 == 0) goto B120;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B119;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B121;
        UnresolvedCall();
        if (x8 == 0) goto B118;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B405;
        if (x8 == 0) goto B123;
        if (x0 == 0) goto B122;
        UnresolvedCall();
        goto B405;

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B414;
        UnresolvedCall();
        goto B323;

    B414:

    B323:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B428;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B444;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B428;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x28 == 0) goto B445;
        // cmp w8, #1
        if (ArmCondition.LT) goto B428;
        goto B420;

    B419:
        // cmp w23, w8
        if (ArmCondition.GE) goto B428;

    B420:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B126;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B125;
        UnresolvedCall();
        if (x8 == 0) goto B128;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (x1 == 0) goto B124;
        if ((w0 & (1UL << 0)) == 0) goto B419;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B130;
        UnresolvedCall();
        goto B419;

    B428:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B430;
        UnresolvedCall();
        UnresolvedCall();

    B430:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B441;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B443;
        UnresolvedCall();
        if (x1 == 0) goto B442;
        if (x8 == 0) goto B440;
        if (x0 == 0) goto B439;
        UnresolvedCall();
        goto B68;

    B116:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B117:
        return Result();

    B118:
        UnresolvedCall();
        goto B142;

    B119:
        UnresolvedCall();
        goto B142;

    B120:
        UnresolvedCall();
        goto B142;

    B121:
        UnresolvedCall();
        goto B142;

    B122:
        UnresolvedCall();
        goto B142;

    B123:
        UnresolvedCall();
        goto B142;

    B124:
        UnresolvedCall();
        goto B142;

    B125:
        UnresolvedCall();
        goto B142;

    B126:
        UnresolvedCall();
        goto B142;

    B127:
        UnresolvedCall();
        goto B142;

    B128:
        UnresolvedCall();
        goto B142;

    B129:
        UnresolvedCall();
        goto B142;

    B130:
        UnresolvedCall();
        goto B142;

    B131:
        UnresolvedCall();
        goto B142;

    B132:
        UnresolvedCall();
        goto B142;

    B133:
        UnresolvedCall();
        goto B142;

    B134:
        UnresolvedCall();
        goto B142;

    B135:
        UnresolvedCall();
        goto B142;

    B136:
        UnresolvedCall();
        goto B142;

    B137:
        UnresolvedCall();
        goto B142;

    B138:
        UnresolvedCall();
        goto B142;

    B139:
        UnresolvedCall();
        goto B142;

    B140:
        UnresolvedCall();
        goto B142;

    B435:
        UnresolvedCall();
        goto B142;

    B436:
        UnresolvedCall();
        goto B142;

    B437:
        UnresolvedCall();
        goto B142;

    B438:
        UnresolvedCall();
        goto B142;

    B439:
        UnresolvedCall();
        goto B142;

    B440:
        UnresolvedCall();
        goto B142;

    B441:
        UnresolvedCall();
        goto B142;

    B442:
        UnresolvedCall();
        goto B142;

    B443:
        UnresolvedCall();
        goto B142;

    B444:
        UnresolvedCall();
        goto B142;

    B445:
        UnresolvedCall();
        goto B142;

    B141:
        UnresolvedCall();

    B142:

    B446:
        UnresolvedCall();

    B447:
        UnresolvedCall();
        goto B376;
        goto B376;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B376;
        goto B376;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B376;
        goto B376;
        goto B376;
        goto B376;
        goto B376;
        goto B376;
        goto B184;
        goto B376;
        goto B184;
        goto B376;

    B376:
        // cmp w1, #1
        if (ArmCondition.NE) goto B379;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B58;
        goto B397;

    B379:
        UnresolvedCall();
        goto B214;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;
        goto B184;

    B184:
        // cmp w1, #1
        if (ArmCondition.NE) goto B212;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B117;
        UnresolvedCall();

    B212:
        UnresolvedCall();

    B214:
        UnresolvedCall();
        UnresolvedCall();
    }

}
