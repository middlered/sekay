// Sekai.CrystalShop.Data.CrystalShopItemData
namespace Sekai.CrystalShop.Data;

class CrystalShopItemData
{
    public CrystalShopItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 3, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B227;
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

    B227:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B97;
        if (w8 == 0) goto B230;
        if (x1 != 0) goto B232;
        goto B7;

    B230:
        UnresolvedCall();
        if (x1 != 0) goto B232;

    B7:
        if (w9 != 0) goto B231;
        UnresolvedCall();

    B231:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B232:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B234;
        if (x1 != 0) goto B237;
        goto B235;

    B234:
        UnresolvedCall();
        if (x1 != 0) goto B237;

    B235:
        if (w9 != 0) goto B236;
        UnresolvedCall();

    B236:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B237:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B239;
        UnresolvedCall();

    B239:
        if (x1 != 0) goto B242;
        if (w9 != 0) goto B241;
        UnresolvedCall();

    B241:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B242:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B244:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B187;
        if ((w9 & (1UL << 0)) != 0) goto B246;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B247;

    B246:
        if ((w9 & (1UL << 0)) != 0) goto B247;

    B30:
        UnresolvedCall();

    B247:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B91;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B244;

    B36:
        if (x20 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.NE) goto B249;
        // cmp w8, #2
        if (ArmCondition.NE) goto B249;
        if (w8 == 0) goto B244;

    B249:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B251;
        UnresolvedCall();
        UnresolvedCall();

    B251:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B98;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;
        if (x22 != 0) goto B46;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B46:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B254:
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
        if (ArmCondition.LT) goto B254;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B259;
        UnresolvedCall();
        goto B260;

    B259:

    B260:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B266;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B102;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B266;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B266;
        goto B263;

    B262:
        // cmp w27, w8
        if (ArmCondition.GE) goto B266;

    B263:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B95;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B94;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B262;
        if (x0 == 0) goto B96;
        UnresolvedCall();
        goto B262;

    B266:
        // cmp w8, #1
        if (ArmCondition.NE) goto B267;
        // cmp x8, #0

    B267:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B269;
        UnresolvedCall();
        UnresolvedCall();

    B269:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B99;
        if (x0 == 0) goto B100;
        UnresolvedCall();
        goto B244;

    B187:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B270:
        if (x8 == 0) goto B275;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B275;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B273;
        UnresolvedCall();
        UnresolvedCall();

    B273:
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
        goto B275;

    B84:
        if (x0 == 0) goto B97;
        UnresolvedCall();

    B275:
        return Result();

    B87:
        UnresolvedCall();
        goto B276;

    B88:
        UnresolvedCall();
        goto B276;

    B89:
        UnresolvedCall();
        goto B276;

    B90:
        UnresolvedCall();
        goto B276;

    B91:
        UnresolvedCall();
        goto B276;

    B92:
        UnresolvedCall();
        goto B276;

    B93:
        UnresolvedCall();
        goto B276;

    B94:
        UnresolvedCall();
        goto B276;

    B95:
        UnresolvedCall();
        goto B276;

    B96:
        UnresolvedCall();
        goto B276;

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();
        goto B276;

    B99:
        UnresolvedCall();
        goto B276;

    B100:
        UnresolvedCall();
        goto B276;

    B101:
        UnresolvedCall();
        goto B276;

    B102:
        UnresolvedCall();
        goto B276;

    B103:
        UnresolvedCall();

    B276:
        goto B282;
        goto B283;
        goto B283;
        goto B282;
        goto B282;
        goto B282;
        goto B285;
        goto B283;
        goto B285;
        goto B283;
        goto B285;
        goto B283;
        goto B285;
        goto B283;
        goto B285;
        goto B285;
        goto B284;
        goto B285;
        goto B285;
        goto B282;
        goto B283;
        goto B285;
        goto B283;
        goto B282;
        goto B282;
        goto B283;
        goto B285;
        goto B283;
        goto B282;
        goto B282;

    B282:
        goto B285;
        goto B285;
        goto B283;
        goto B283;
        goto B285;
        goto B283;
        goto B285;
        goto B285;
        goto B285;
        goto B283;
        goto B283;
        goto B283;
        goto B283;
        goto B283;
        goto B285;
        goto B283;
        goto B283;

    B283:

    B284:

    B285:
        // cmp w1, #1
        if (ArmCondition.NE) goto B287;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B270;
        UnresolvedCall();

    B287:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
