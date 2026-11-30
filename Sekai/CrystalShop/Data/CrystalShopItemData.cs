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
        if ((w8 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B158:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B97;
        if (w8 == 0) goto B161;
        if (x23 != 0) goto B10;
        goto B7;

    B161:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B163;
        if (x23 != 0) goto B164;
        goto B14;

    B163:
        UnresolvedCall();
        if (x23 != 0) goto B164;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B164:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B165;
        UnresolvedCall();

    B165:
        if (x23 != 0) goto B23;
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

    B166:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B187;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B168;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B168;

    B30:
        UnresolvedCall();

    B168:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B91;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B166;

    B36:
        if (x20 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.NE) goto B170;
        // cmp w8, #2
        if (ArmCondition.NE) goto B170;
        if (w8 == 0) goto B166;

    B170:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B98;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B99;
        UnresolvedCall();
        if (x27 == 0) goto B45;
        if (x27 != 0) goto B46;

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B193;

    B46:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B174:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x25 == 0) goto B87;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x28 == 0) goto B89;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B88;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B174;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B179;
        UnresolvedCall();

    B179:
        UnresolvedCall();
        if (w8 == 0) goto B185;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x27 == 0) goto B102;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B185;
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B185;
        goto B182;

    B181:
        // cmp w23, w8
        if (ArmCondition.GE) goto B185;

    B182:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x28 == 0) goto B95;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x27 == 0) goto B94;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B181;
        if (x0 == 0) goto B96;
        UnresolvedCall();
        goto B181;

    B185:
        // cmp w8, #1
        if (ArmCondition.NE) goto B186;
        // cmp x8, #0

    B186:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B100;
        if (x0 == 0) goto B101;
        UnresolvedCall();
        goto B166;

    B187:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B188:
        if (x8 == 0) goto B192;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B192;
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        if (x8 == 0) goto B97;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B97;
        UnresolvedCall();
        if (w8 == 0) goto B84;
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B192;

    B84:
        if (x0 == 0) goto B97;
        UnresolvedCall();

    B192:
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

    B193:
        UnresolvedCall();
        goto B104;

    B103:
        UnresolvedCall();

    B104:
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;
        goto B226;

    B226:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B188;
        UnresolvedCall();

    B157:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
