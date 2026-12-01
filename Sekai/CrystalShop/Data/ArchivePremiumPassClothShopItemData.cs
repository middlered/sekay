// Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData
namespace Sekai.CrystalShop.Data;

class ArchivePremiumPassClothShopItemData
{
    public ArchivePremiumPassClothShopItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 6, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B260;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B260:
        if (x23 == 0) goto B142;
        if (w8 == 0) goto B262;
        if (x22 != 0) goto B264;
        goto B7;

    B262:
        UnresolvedCall();
        if (x22 != 0) goto B264;

    B7:
        if (w9 != 0) goto B263;
        UnresolvedCall();

    B263:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B264:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B266;
        if (x22 != 0) goto B269;
        goto B267;

    B266:
        UnresolvedCall();
        if (x22 != 0) goto B269;

    B267:
        if (w9 != 0) goto B268;
        UnresolvedCall();

    B268:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B269:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B271;
        UnresolvedCall();

    B271:
        if (x22 != 0) goto B274;
        if (w9 != 0) goto B273;
        UnresolvedCall();

    B273:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B274:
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
        if (ArmCondition.LT) goto B303;
        goto B160;

    B209:

    B277:
        // cmp x19, x8
        if (ArmCondition.GE) goto B303;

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
        if (ArmCondition.MI) goto B277;
        if (x25 == 0) goto B307;

    B38:

    B258:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B282;
        // cmp w8, #0
        if (ArmCondition.GT) goto B258;
        goto B45;

    B282:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmn w26, #1
        if (ArmCondition.NE) goto B38;
        goto B46;

    B45:
        if ((w19 & (1UL << 0)) == 0) goto B209;

    B46:
        if (w8 == 0) goto B167;
        if (x26 != 0) goto B283;
        goto B50;

    B167:
        UnresolvedCall();
        if (x26 != 0) goto B283;

    B50:
        if (w9 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B283:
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
        if ((w9 & (1UL << 0)) != 0) goto B218;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B67;
        goto B285;

    B218:
        if ((w9 & (1UL << 0)) != 0) goto B285;

    B67:
        UnresolvedCall();

    B285:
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
        if ((w9 & (1UL << 0)) != 0) goto B222;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B75;
        goto B175;

    B222:
        if ((w9 & (1UL << 0)) != 0) goto B175;

    B75:
        UnresolvedCall();

    B175:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x26 == 0) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.ArchivePremiumPassClothShopItemData.GenerateSetting(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B115;
        if (x0 == 0) goto B113;
        UnresolvedCall();
        goto B70;

    B80:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B81:
        if ((w8 & (1UL << 0)) != 0) goto B224;
        UnresolvedCall();

    B224:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B236;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B142;
        MasterDataManager.GetMasterResourceBox(/* … */);
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B142;
        if (x22 == 0) goto B142;
        // cmp w8, #1
        if (ArmCondition.LT) goto B236;
        goto B293;

    B291:
        UnresolvedCall();

    B292:
        // cmp w20, w8
        if (ArmCondition.GE) goto B236;

    B293:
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
        if (w0 == 0) goto B292;
        if (x8 == 0) goto B142;
        if (x0 != 0) goto B291;
        goto B142;

    B236:
        if (w8 == 0) goto B298;
        if (x1 != 0) goto B239;
        goto B100;

    B298:
        UnresolvedCall();
        if (x1 != 0) goto B239;

    B100:
        if (w9 != 0) goto B169;
        UnresolvedCall();

    B169:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B239:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        goto B299;

    B105:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B142;

    B299:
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
        goto B277;

    B113:
        UnresolvedCall();
        goto B140;

    B114:
        UnresolvedCall();
        goto B140;

    B115:
        UnresolvedCall();
        goto B140;
        goto B246;
        goto B246;
        goto B246;
        goto B246;
        goto B246;
        goto B246;
        goto B246;
        goto B246;
        goto B246;

    B246:
        // cmp w1, #1
        if (ArmCondition.NE) goto B254;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x26 == 0) goto B81;
        UnresolvedCall();

    B303:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B304:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B137;
        if ((w9 & (1UL << 0)) != 0) goto B249;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B134;
        goto B305;

    B249:
        if ((w9 & (1UL << 0)) != 0) goto B305;

    B134:
        UnresolvedCall();

    B305:
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.ArchivePremiumPassClothShopItemData.GenerateSetting(/* … */);
        if (x22 == 0) goto B139;
        UnresolvedCall();
        goto B304;

    B137:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B138:
        return Result();

    B139:
        UnresolvedCall();

    B140:

    B307:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 != 0) goto B253;

    B142:
        UnresolvedCall();

    B253:
        UnresolvedCall();
        UnresolvedCall();

    B254:
        UnresolvedCall();

    B145:
        UnresolvedCall();
        goto B255;
        goto B255;
        goto B255;

    B255:
        // cmp w1, #1
        if (ArmCondition.NE) goto B136;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B138;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        goto B145;
        UnresolvedCall();
    }

    private ShopBaseItemData.Setting GenerateSetting(UserShopItemData item, DateTime serverDateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B130:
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
        if (x0 == 0) goto B160;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B56;
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x23 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B103;
        goto B138;

    B136:
        UnresolvedCall();

    B137:
        // cmp w21, w8
        if (ArmCondition.GE) goto B103;

    B138:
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
        if ((w0 & (1UL << 0)) != 0) goto B137;
        if (x0 != 0) goto B136;
        goto B56;

    B103:
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B158;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B56;
        MasterDataManager.GetMasterResourceBox(/* … */);
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x24 == 0) goto B56;
        if (x23 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B158;
        goto B152;

    B109:
        UnresolvedCall();

    B151:
        // cmp w21, w8
        if (ArmCondition.GE) goto B158;

    B152:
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
        if ((w0 & (1UL << 0)) != 0) goto B151;
        if (x0 != 0) goto B109;

    B56:
        UnresolvedCall();

    B158:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;
        goto B161;

    B160:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);

    B161:
        return Result();
    }

}
