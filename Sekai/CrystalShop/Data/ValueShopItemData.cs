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
        // Generated implementations: 3, 92 bytes total.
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
        if (x27 == 0) goto B274;
        if (w8 != 0) goto B215;
        UnresolvedCall();

    B215:
        if (x23 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B217;
        if (x25 != 0) goto B16;
        goto B13;

    B217:
        UnresolvedCall();
        if (x25 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B219;
        if (x25 == 0) goto B21;

    B18:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B24;
        goto B274;

    B219:
        UnresolvedCall();
        if (x25 != 0) goto B18;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B274;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B131;
        goto B33;

    B220:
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
        if ((w0 & (1UL << 0)) == 0) goto B224;
        if (x24 == 0) goto B132;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B222;

    B46:

    B222:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B133;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B135;
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (w8 == 0) goto B55;
        if (x20 == 0) goto B141;
        UnresolvedCall();
        goto B220;

    B55:
        if (x22 == 0) goto B139;
        UnresolvedCall();
        goto B220;

    B224:
        if (x25 == 0) goto B225;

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

    B225:
        if (x24 != 0) goto B275;
        if (x22 == 0) goto B274;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B136;
        if (x0 == 0) goto B137;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B138;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B227;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B68;

    B227:
        if (x27 == 0) goto B140;
        // cmp w8, #1
        if (ArmCondition.NE) goto B83;
        // cmp w8, #2
        if (ArmCondition.NE) goto B83;
        if (w8 == 0) goto B68;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B229;
        UnresolvedCall();
        UnresolvedCall();

    B229:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B263;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B264;
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x24 == 0) goto B265;
        if (x23 == 0) goto B266;
        // cmp w8, #1
        if (ArmCondition.LT) goto B96;
        goto B234;

    B233:
        // cmp w21, w8
        if (ArmCondition.GE) goto B96;

    B234:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x28 == 0) goto B120;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B118;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B121;
        UnresolvedCall();
        if (x8 == 0) goto B119;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B233;
        if (x8 == 0) goto B123;
        if (x0 == 0) goto B122;
        UnresolvedCall();
        goto B233;

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B242;
        UnresolvedCall();
        goto B99;

    B242:

    B99:
        UnresolvedCall();
        if (w8 == 0) goto B256;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x27 == 0) goto B272;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B256;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x28 == 0) goto B273;
        // cmp w8, #1
        if (ArmCondition.LT) goto B256;
        goto B248;

    B247:
        // cmp w23, w8
        if (ArmCondition.GE) goto B256;

    B248:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B124;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B125;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B126;
        UnresolvedCall();
        if (x8 == 0) goto B127;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (x1 == 0) goto B128;
        if ((w0 & (1UL << 0)) == 0) goto B247;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B130;
        UnresolvedCall();
        goto B247;

    B256:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B258;
        UnresolvedCall();
        UnresolvedCall();

    B258:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B267;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B269;
        UnresolvedCall();
        if (x1 == 0) goto B270;
        if (x8 == 0) goto B271;
        if (x0 == 0) goto B268;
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

    B263:
        UnresolvedCall();
        goto B142;

    B264:
        UnresolvedCall();
        goto B142;

    B265:
        UnresolvedCall();
        goto B142;

    B266:
        UnresolvedCall();
        goto B142;

    B267:
        UnresolvedCall();
        goto B142;

    B268:
        UnresolvedCall();
        goto B142;

    B269:
        UnresolvedCall();
        goto B142;

    B270:
        UnresolvedCall();
        goto B142;

    B271:
        UnresolvedCall();
        goto B142;

    B272:
        UnresolvedCall();
        goto B142;

    B273:
        UnresolvedCall();
        goto B142;

    B141:
        UnresolvedCall();

    B142:

    B274:
        UnresolvedCall();

    B275:
        UnresolvedCall();
        goto B180;
        goto B183;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B180;
        goto B183;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B180;
        goto B180;
        goto B183;
        goto B180;
        goto B180;
        goto B183;
        goto B210;

    B180:
        goto B184;
        goto B210;
        goto B183;

    B183:

    B184:
        // cmp w1, #1
        if (ArmCondition.NE) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B58;
        goto B225;

    B188:
        UnresolvedCall();
        goto B214;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;

    B210:
        // cmp w1, #1
        if (ArmCondition.NE) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B117;
        UnresolvedCall();

    B213:
        UnresolvedCall();

    B214:
        UnresolvedCall();
        UnresolvedCall();
    }

}
