// Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData
namespace Sekai.CrystalShop.Data;

class ArchivePremiumPassClothShopItemData
{
    public ArchivePremiumPassClothShopItemData()
    {
        TailCall(Sekai.CrystalShop.Data.ShopBaseItemData..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 6, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B308;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B308:
        if (x20 == 0) goto B142;
        if (w8 == 0) goto B310;
        if (x1 != 0) goto B312;
        goto B7;

    B310:
        UnresolvedCall();
        if (x1 != 0) goto B312;

    B7:
        if (w9 != 0) goto B311;
        UnresolvedCall();

    B311:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B312:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B313;
        if (x1 != 0) goto B316;
        goto B314;

    B313:
        UnresolvedCall();
        if (x1 != 0) goto B316;

    B314:
        if (w9 != 0) goto B315;
        UnresolvedCall();

    B315:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B316:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B317;
        UnresolvedCall();

    B317:
        if (x1 != 0) goto B321;
        if (w9 != 0) goto B320;
        UnresolvedCall();

    B320:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B321:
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
        if (ArmCondition.LT) goto B128;
        goto B160;

    B209:

    B324:
        // cmp x9, x8
        if (ArmCondition.GE) goto B128;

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
        if (ArmCondition.MI) goto B324;
        if (x25 == 0) goto B361;

    B38:

    B360:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ArchivePremiumPassClothShopItemData.<>c__DisplayClass0_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B328;
        // cmp w8, #0
        if (ArmCondition.GT) goto B360;
        goto B45;

    B328:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmn w26, #1
        if (ArmCondition.NE) goto B38;
        goto B46;

    B45:
        if ((w19 & (1UL << 0)) == 0) goto B209;

    B46:
        if (w8 == 0) goto B167;
        if (x26 != 0) goto B329;
        goto B50;

    B167:
        UnresolvedCall();
        if (x26 != 0) goto B329;

    B50:
        if (w9 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B329:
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
        goto B332;

    B218:
        if ((w9 & (1UL << 0)) != 0) goto B332;

    B67:
        UnresolvedCall();

    B332:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B142;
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
        if (x8 == 0) goto B115;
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
        if ((w8 & (1UL << 0)) == 0) goto B347;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B142;
        MasterDataManager.GetMasterResourceBox(/* … */);
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x25 == 0) goto B142;
        if (x23 == 0) goto B142;
        // cmp w8, #1
        if (ArmCondition.LT) goto B347;
        goto B340;

    B339:
        // cmp w19, w8
        if (ArmCondition.GE) goto B347;

    B340:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x25 == 0) goto B142;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B142;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x27 == 0) goto B142;
        UnresolvedCall();
        if (x8 == 0) goto B142;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (w0 == 0) goto B339;
        if (x8 == 0) goto B142;
        if (x0 == 0) goto B142;
        UnresolvedCall();
        goto B339;

    B347:
        if (w8 == 0) goto B349;
        if (x1 != 0) goto B239;
        goto B100;

    B349:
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
        goto B350;

    B105:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B142;

    B350:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x25 == 0) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        if (x0 == 0) goto B142;
        UnresolvedCall();
        if (x1 == 0) goto B142;
        if (x8 == 0) goto B142;
        if (x0 == 0) goto B142;
        UnresolvedCall();
        goto B324;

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

    B128:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B356:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B137;
        if ((w9 & (1UL << 0)) != 0) goto B249;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B134;
        goto B357;

    B249:
        if ((w9 & (1UL << 0)) != 0) goto B357;

    B134:
        UnresolvedCall();

    B357:
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.ArchivePremiumPassClothShopItemData.GenerateSetting(/* … */);
        if (x22 == 0) goto B139;
        UnresolvedCall();
        goto B356;

    B137:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B138:
        return Result();

    B139:
        UnresolvedCall();

    B140:

    B361:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ArchivePremiumPassClothShopItemData.<>c__DisplayClass0_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 != 0) goto B253;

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
        if ((w8 & (1UL << 0)) != 0) goto B162;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B162:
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
        if (x0 == 0) goto B204;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B56;
        UnresolvedCall();
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x20 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B103;
        goto B169;

    B168:
        // cmp w19, w8
        if (ArmCondition.GE) goto B103;

    B169:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x23 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B56;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x25 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (w0 == 0) goto B67;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        UnresolvedCall();

    B67:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B168;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        goto B168;

    B103:
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B199;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 == 0) goto B56;
        MasterDataManager.GetMasterResourceBox(/* … */);
        CrystalShop.Data.ShopBaseItemData.AppendCostumeDataToCheckList(/* … */);
        if (x22 == 0) goto B56;
        if (x28 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B199;
        goto B188;

    B109:
        UnresolvedCall();

    B187:
        // cmp w20, w8
        if (ArmCondition.GE) goto B199;

    B188:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x22 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B56;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        CrystalShop.Data.ShopBaseItemData.ExistFigureSetting(/* … */);
        if (w0 == 0) goto B78;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        UnresolvedCall();

    B78:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B187;
        if (x8 == 0) goto B56;
        if (x0 != 0) goto B109;

    B56:
        UnresolvedCall();

    B199:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x21 == 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        goto B205;

    B204:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);

    B205:
        return Result();
    }

}
