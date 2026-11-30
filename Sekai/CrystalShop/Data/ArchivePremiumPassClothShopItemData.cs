// Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData
namespace Sekai.CrystalShop.Data;

class ArchivePremiumPassClothShopItemData
{
    public ArchivePremiumPassClothShopItemData()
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
        // Generated implementations: 6, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B153:
        if (x23 == 0) goto B142;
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
        if (x22 != 0) goto B154;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B154:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B142;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B142;
        MasterDataManager.GetMasterBillingShopItemGroup(/* … */);
        if (x0 == 0) goto B142;
        // cmp w8, #1
        if (ArmCondition.LT) goto B190;
        goto B160;

    B158:

    B159:
        // cmp x19, x8
        if (ArmCondition.GE) goto B190;

    B160:
        if (x20 == 0) goto B142;
        UnresolvedCall();
        if (w0 == 0) goto B34;
        // cmp w2, #1
        if (ArmCondition.LT) goto B35;
        System.Array.Clear(/* … */);
        goto B35;

    B34:

    B35:
        if (ArmCondition.MI) goto B159;
        if (x25 == 0) goto B192;

    B38:

    B163:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B165;
        // cmp w8, #0
        if (ArmCondition.GT) goto B163;
        goto B45;

    B165:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmn w26, #1
        if (ArmCondition.NE) goto B38;
        goto B46;

    B45:
        if ((w19 & (1UL << 0)) == 0) goto B158;

    B46:
        if (w8 == 0) goto B167;
        if (x26 != 0) goto B170;
        goto B50;

    B167:
        UnresolvedCall();
        if (x26 != 0) goto B170;

    B50:
        if (w9 != 0) goto B169;
        UnresolvedCall();

    B169:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B170:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B142;
        if (x25 == 0) goto B142;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B142;
        if (x0 == 0) goto B142;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B63;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B63;

    B62:

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B67;
        goto B172;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B172;

    B67:
        UnresolvedCall();

    B172:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B142;
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x0 == 0) goto B142;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B75;
        goto B175;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B175;

    B75:
        UnresolvedCall();

    B175:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x26 == 0) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.ArchivePremiumPassClothShopItemData.GenerateSetting(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B114;
        if (x0 == 0) goto B115;
        UnresolvedCall();
        goto B70;

    B80:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B81:
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        if (w8 == 0) goto B96;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x26 == 0) goto B142;
        MasterDataManager.GetMasterResourceBox(/* … */);
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B142;
        if (x23 == 0) goto B142;
        // cmp w8, #1
        if (ArmCondition.LT) goto B96;
        goto B179;

    B178:
        UnresolvedCall();

    B89:
        // cmp w20, w8
        if (ArmCondition.GE) goto B96;

    B179:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x26 == 0) goto B142;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x25 == 0) goto B142;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (w0 == 0) goto B89;
        if (x8 == 0) goto B142;
        if (x0 != 0) goto B178;
        goto B142;

    B96:
        if (w8 == 0) goto B184;
        if (x25 != 0) goto B103;
        goto B100;

    B184:
        UnresolvedCall();
        if (x25 != 0) goto B103;

    B100:
        if (w9 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B103:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        goto B185;

    B105:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B142;

    B185:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x25 == 0) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B142;
        if (x0 == 0) goto B142;
        UnresolvedCall();
        goto B159;

    B113:
        UnresolvedCall();
        goto B140;

    B114:
        UnresolvedCall();
        goto B140;

    B115:
        UnresolvedCall();
        goto B140;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;

    B125:
        // cmp w1, #1
        if (ArmCondition.NE) goto B144;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x26 == 0) goto B81;
        UnresolvedCall();

    B190:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B129:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B137;
        if ((w9 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B134;
        goto B135;

    B133:
        if ((w9 & (1UL << 0)) != 0) goto B135;

    B134:
        UnresolvedCall();

    B135:
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.ArchivePremiumPassClothShopItemData.GenerateSetting(/* … */);
        if (x22 == 0) goto B139;
        UnresolvedCall();
        goto B129;

    B137:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B138:
        return Result();

    B139:
        UnresolvedCall();

    B140:

    B192:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 != 0) goto B143;

    B142:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        UnresolvedCall();

    B144:
        UnresolvedCall();

    B145:
        UnresolvedCall();
        goto B148;
        goto B148;
        goto B148;

    B148:
        // cmp w1, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B138;
        UnresolvedCall();

    B151:
        UnresolvedCall();
        goto B145;
        UnresolvedCall();
    }

    private ShopBaseItemData.Setting GenerateSetting(UserShopItemData item, DateTime serverDateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B58:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B56;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B56;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B83;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B56;
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x23 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B65;

    B64:
        // cmp w21, w8
        if (ArmCondition.GE) goto B27;

    B65:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x25 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x26 == 0) goto B56;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (w0 == 0) goto B67;
        if (x0 == 0) goto B56;
        UnresolvedCall();

    B67:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        goto B64;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        if (w8 == 0) goto B82;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x25 == 0) goto B56;
        MasterDataManager.GetMasterResourceBox(/* … */);
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x24 == 0) goto B56;
        if (x23 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B82;
        goto B75;

    B74:
        // cmp w21, w8
        if (ArmCondition.GE) goto B82;

    B75:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x24 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x25 == 0) goto B56;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (w0 == 0) goto B78;
        if (x0 == 0) goto B56;
        UnresolvedCall();

    B78:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B74;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        goto B74;

    B82:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;
        goto B55;

    B83:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);

    B55:
        return Result();

    B56:
        UnresolvedCall();
    }

}
