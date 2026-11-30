// Sekai.CrystalShop.Data.ValueShopItemData
namespace Sekai.CrystalShop.Data;

class ValueShopItemData
{
    public ValueShopItemData()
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
        if (x27 == 0) goto B143;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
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
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x20 == 0) goto B21;

    B18:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B24;
        goto B143;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B143;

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
        if (x0 == 0) goto B124;
        goto B33;

    B32:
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
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x19 == 0) goto B125;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B126;
        if (x0 == 0) goto B127;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B128;
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (w8 == 0) goto B55;
        if (x23 == 0) goto B141;
        UnresolvedCall();
        goto B32;

    B55:
        if (x22 == 0) goto B132;
        UnresolvedCall();
        goto B32;

    B57:
        if (x24 == 0) goto B65;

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

    B65:
        if (x19 != 0) goto B212;
        if (x22 == 0) goto B143;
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
        if (x22 == 0) goto B129;
        if (x0 == 0) goto B130;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B131;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B79;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B68;

    B79:
        if (x23 == 0) goto B133;
        // cmp w8, #1
        if (ArmCondition.NE) goto B83;
        // cmp w8, #2
        if (ArmCondition.NE) goto B83;
        if (w8 == 0) goto B68;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();

    B85:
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
        goto B91;

    B90:
        // cmp w24, w8
        if (ArmCondition.GE) goto B96;

    B91:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B118;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x25 == 0) goto B119;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B90;
        if (x0 == 0) goto B120;
        UnresolvedCall();
        goto B90;

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        goto B99;

    B98:

    B99:
        UnresolvedCall();
        if (w8 == 0) goto B111;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B139;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B111;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x26 == 0) goto B140;
        // cmp w8, #1
        if (ArmCondition.LT) goto B111;
        goto B106;

    B105:
        // cmp w27, w8
        if (ArmCondition.GE) goto B111;

    B106:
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
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if (x0 == 0) goto B123;
        UnresolvedCall();
        goto B105;

    B111:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        UnresolvedCall();

    B113:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B138;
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

    B143:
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
        goto B180;
        goto B180;
        goto B183;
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
        if (x24 != 0) goto B58;
        goto B65;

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

    B210:
        // cmp w1, #1
        if (ArmCondition.NE) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B117;

    B212:
        UnresolvedCall();

    B213:
        UnresolvedCall();

    B214:
        UnresolvedCall();
        UnresolvedCall();
    }

}
