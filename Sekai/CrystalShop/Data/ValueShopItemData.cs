// Sekai.CrystalShop.Data.ValueShopItemData
namespace Sekai.CrystalShop.Data;

class ValueShopItemData
{
    public ValueShopItemData()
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
        if (x27 == 0) goto B502;
        if (w8 != 0) goto B460;
        UnresolvedCall();

    B460:
        if (x1 != 0) goto B462;
        if (w9 != 0) goto B461;
        UnresolvedCall();

    B461:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B462:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B464;
        if (x1 != 0) goto B466;
        goto B13;

    B464:
        UnresolvedCall();
        if (x1 != 0) goto B466;

    B13:
        if (w9 != 0) goto B465;
        UnresolvedCall();

    B465:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B466:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B469;
        if (x1 == 0) goto B298;

    B468:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B300;
        goto B502;

    B469:
        UnresolvedCall();
        if (x1 != 0) goto B468;

    B298:
        if (w9 != 0) goto B299;
        UnresolvedCall();

    B299:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B502;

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
        if (x0 == 0) goto B124;
        goto B33;

    B470:
        if (x19 == 0) goto B124;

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
        if ((w0 & (1UL << 0)) == 0) goto B474;
        if (x19 == 0) goto B128;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B472;

    B46:

    B472:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B126;
        if (x0 == 0) goto B127;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (w8 == 0) goto B55;
        if (x23 == 0) goto B141;
        UnresolvedCall();
        goto B470;

    B55:
        if (x22 == 0) goto B132;
        UnresolvedCall();
        goto B470;

    B474:
        if (x24 == 0) goto B475;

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

    B475:
        if (x19 != 0) goto B381;
        if (x22 == 0) goto B502;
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
        if (x22 == 0) goto B130;
        if (x0 == 0) goto B131;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B129;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B477;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B68;

    B477:
        if (x23 == 0) goto B133;
        // cmp w8, #1
        if (ArmCondition.NE) goto B83;
        // cmp w8, #2
        if (ArmCondition.NE) goto B83;
        if (w8 == 0) goto B68;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B479;
        UnresolvedCall();
        UnresolvedCall();

    B479:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x19 == 0) goto B135;
        if (x27 == 0) goto B136;
        // cmp w8, #1
        if (ArmCondition.LT) goto B96;
        goto B483;

    B482:
        // cmp w24, w8
        if (ArmCondition.GE) goto B96;

    B483:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B119;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x25 == 0) goto B118;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B482;
        if (x0 == 0) goto B120;
        UnresolvedCall();
        goto B482;

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B488;
        UnresolvedCall();
        goto B323;

    B488:

    B323:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B498;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B139;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B498;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x26 == 0) goto B140;
        // cmp w8, #1
        if (ArmCondition.LT) goto B498;
        goto B493;

    B492:
        // cmp w27, w8
        if (ArmCondition.GE) goto B498;

    B493:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B121;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x24 == 0) goto B122;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B492;
        if (x0 == 0) goto B123;
        UnresolvedCall();
        goto B492;

    B498:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B500;
        UnresolvedCall();
        UnresolvedCall();

    B500:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B138;
        if (x0 == 0) goto B137;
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

    B141:
        UnresolvedCall();

    B142:

    B502:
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
        if (x24 != 0) goto B58;
        goto B475;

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

    B184:
        // cmp w1, #1
        if (ArmCondition.NE) goto B212;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B117;

    B381:
        UnresolvedCall();

    B212:
        UnresolvedCall();

    B214:
        UnresolvedCall();
        UnresolvedCall();
    }

}
