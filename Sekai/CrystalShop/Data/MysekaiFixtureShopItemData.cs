// Sekai.CrystalShop.Data.MysekaiFixtureShopItemData
namespace Sekai.CrystalShop.Data;

class MysekaiFixtureShopItemData
{
    public MysekaiFixtureShopItemData()
    {
        TailCall(Sekai.CrystalShop.Data.ShopBaseItemData..ctor);
    }

    public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)
    {
        // Generated implementations: 3, 72 bytes total.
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

    B2:
        if (x19 == 0) goto B34;
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B57;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B57;

    B7:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CrystalShop.Data.MysekaiFixtureShopItemData.FilterFixtureItems(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterBillingShopItemGroup(/* … */);
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B72;
        goto B63;

    B62:
        UnresolvedCall();

    B22:
        // cmp x20, x8
        if (ArmCondition.GE) goto B72;

    B63:
        CrystalShop.Data.MysekaiFixtureShopItemData.ExtractGroupItems(/* … */);
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B22;
        if (w9 == 0) goto B68;
        if (x25 != 0) goto B70;
        goto B69;

    B68:
        UnresolvedCall();
        if (x25 != 0) goto B70;

    B69:
        if (w10 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CrystalShop.Data.MysekaiFixtureShopItemData.CreateGroupSetting(/* … */);
        if (x0 == 0) goto B22;
        if (x0 != 0) goto B62;

    B34:
        UnresolvedCall();

    B72:
        if (x23 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.MysekaiFixtureShopItemData.GenerateSetting(/* … */);
        if (x20 == 0) goto B75;
        UnresolvedCall();
        goto B37;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return Result();

    B75:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ShopBaseItemData.Setting CreateGroupSetting(MasterBillingShopItemGroup group, List<UserShopItemData> groupItems, DateTime serverDateTime)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B115:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        if (x23 == 0) goto B124;
        if (x21 == 0) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterBillingShopItemGroup.GetMasterBillingShopItems;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B124;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B124;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B14;

    B12:
        goto B62;

    B13:

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B118;

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B118;

    B18:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B120;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B124;
        MasterDataManager.GetMasterMysekaiLiveMissionRewardGameCharacter(/* … */);
        if (x0 == 0) goto B120;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B119;

    B104:
        if ((w9 & (1UL << 0)) != 0) goto B119;

    B28:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B68;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B66;
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B70;
        UnresolvedCall();
        goto B23;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B120:
        if (x20 == 0) goto B124;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B121;

    B108:
        if ((w9 & (1UL << 0)) != 0) goto B121;

    B44:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x23 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.MysekaiFixtureShopItemData.GenerateSetting(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B64;
        UnresolvedCall();
        goto B39;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B122:
        if (w8 == 0) goto B52;
        if (x22 != 0) goto B56;
        goto B53;

    B52:
        UnresolvedCall();
        if (x22 != 0) goto B56;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        goto B123;

    B58:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B124;

    B123:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B124;

    B62:
        return Result();

    B63:
        UnresolvedCall();
        goto B71;

    B64:
        UnresolvedCall();
        goto B71;

    B124:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B120;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        goto B97;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B122;
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<UserShopItemData> ExtractGroupItems(MasterBillingShopItemGroup group, List<UserShopItemData> unGroupedItems)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        if (ArmCondition.MI) goto B15;
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B11;
        goto B25;

    B7:
        // cmp w22, #0
        if (ArmCondition.LE) goto B15;

    B25:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.MysekaiFixtureShopItemData.<>c__DisplayClass3_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B7;

    B11:

    B26:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.MysekaiFixtureShopItemData.<>c__DisplayClass3_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        // cmp w22, #0
        if (ArmCondition.GT) goto B26;

    B15:
        return Result();

    B27:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.MysekaiFixtureShopItemData.<>c__DisplayClass3_0>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<UserShopItemData> FilterFixtureItems(IEnumerable<UserShopItemData> allItems)
    {
        if ((w8 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B107;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B90;

    B8:

    B90:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        goto B12;

    B92:
        if (x20 == 0) goto B47;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        if (x20 == 0) goto B49;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B94;

    B25:

    B94:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B48;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B92;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B92;
        if (x19 == 0) goto B51;
        UnresolvedCall();
        goto B92;

    B99:
        if (x21 == 0) goto B106;

    B100:
        if (x9 == 0) goto B104;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B102;

    B104:
        UnresolvedCall();
        goto B83;

    B105:

    B83:
        CallIndirect(x8);

    B106:
        if (x20 != 0) goto B108;
        return Result();

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B100;
        goto B106;

    B114:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ShopBaseItemData.Setting GenerateSetting(UserShopItemData item, DateTime serverDateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B95:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B76;
        if (x20 == 0) goto B76;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B33;
        UnresolvedCall();
        if (x19 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B101:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B101;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B113;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B113;
        if (x27 == 0) goto B113;
        // cmp w8, #1
        if (ArmCondition.LT) goto B113;

    B108:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B108;

    B113:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x20 == 0) goto B33;
        if (x8 == 0) goto B33;
        goto B32;

    B76:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

}
