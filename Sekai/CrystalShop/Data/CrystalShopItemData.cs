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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B97;
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x22 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x22 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B74;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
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
        if (ArmCondition.EQ) goto B25;

    B36:
        if (x20 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        if (w8 == 0) goto B25;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();

    B42:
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
        if (x0 == 0) goto B102;

    B46:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B48:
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
        if (ArmCondition.LT) goto B48;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        UnresolvedCall();
        if (w8 == 0) goto B67;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B101;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B67;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B67;
        goto B62;

    B61:
        // cmp w27, w8
        if (ArmCondition.GE) goto B67;

    B62:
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
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x0 == 0) goto B96;
        UnresolvedCall();
        goto B61;

    B67:
        // cmp w8, #1
        if (ArmCondition.NE) goto B69;
        // cmp x8, #0

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();

    B71:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B100;
        if (x0 == 0) goto B99;
        UnresolvedCall();
        goto B25;

    B74:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B75:
        if (x8 == 0) goto B86;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B86;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B97;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B84;
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B86;

    B84:
        if (x0 == 0) goto B97;
        UnresolvedCall();

    B86:
        return Result();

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

    B103:
        UnresolvedCall();

    B104:
        goto B134;
        goto B151;
        goto B151;
        goto B153;
        goto B151;
        goto B134;
        goto B134;
        goto B134;
        goto B154;
        goto B151;
        goto B151;
        goto B148;
        goto B151;
        goto B148;
        goto B148;
        goto B148;
        goto B152;
        goto B154;
        goto B148;
        goto B134;
        goto B151;
        goto B148;
        goto B151;
        goto B134;
        goto B134;
        goto B151;
        goto B154;
        goto B151;
        goto B134;
        goto B134;

    B134:
        goto B154;
        goto B148;
        goto B148;
        goto B148;
        goto B151;
        goto B151;
        goto B151;
        goto B148;
        goto B148;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;

    B148:
        goto B153;
        goto B151;
        goto B151;

    B151:

    B152:

    B153:

    B154:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B75;
        UnresolvedCall();

    B157:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
