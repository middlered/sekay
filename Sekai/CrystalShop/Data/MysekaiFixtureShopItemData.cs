// Sekai.CrystalShop.Data.MysekaiFixtureShopItemData
namespace Sekai.CrystalShop.Data;

class MysekaiFixtureShopItemData
{
    public MysekaiFixtureShopItemData()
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
        // Generated implementations: 3, 84 bytes total.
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
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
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
        if (ArmCondition.LT) goto B35;
        goto B23;

    B21:
        UnresolvedCall();

    B22:
        // cmp x20, x8
        if (ArmCondition.GE) goto B35;

    B23:
        CrystalShop.Data.MysekaiFixtureShopItemData.ExtractGroupItems(/* … */);
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B22;
        if (w8 == 0) goto B28;
        if (x26 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x26 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CrystalShop.Data.MysekaiFixtureShopItemData.CreateGroupSetting(/* … */);
        if (x1 == 0) goto B22;
        if (x0 != 0) goto B21;

    B34:
        UnresolvedCall();

    B35:
        if (x26 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        CrystalShop.Data.MysekaiFixtureShopItemData.GenerateSetting(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        goto B37;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        return Result();

    B47:
        UnresolvedCall();
        goto B51;
        goto B50;
        goto B50;

    B50:

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ShopBaseItemData.Setting CreateGroupSetting(MasterBillingShopItemGroup group, List<UserShopItemData> groupItems, DateTime serverDateTime)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        if (x23 == 0) goto B65;
        if (x21 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterBillingShopItemGroup.GetMasterBillingShopItems;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B14;

    B12:
        goto B62;

    B13:

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        MasterDataManager.GetMasterMysekaiLiveMissionRewardGameCharacter(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B67;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B66;
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B70;
        UnresolvedCall();
        goto B23;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B37:
        if (x20 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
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

    B49:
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
        goto B60;

    B58:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B65;

    B60:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B65;

    B62:
        return Result();

    B63:
        UnresolvedCall();
        goto B71;

    B64:
        UnresolvedCall();
        goto B71;

    B65:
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
        if (x23 == 0) goto B37;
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
        if (x22 == 0) goto B49;
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<UserShopItemData> ExtractGroupItems(MasterBillingShopItemGroup group, List<UserShopItemData> unGroupedItems)
    {
        // Generated implementations: 1, 40 bytes total.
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
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B11;
        goto B8;

    B7:
        // cmp w22, #0
        if (ArmCondition.LE) goto B15;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        // cmp w22, #0
        if (ArmCondition.GT) goto B12;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B45;
        goto B12;

    B11:
        if (x21 == 0) goto B45;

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
        if ((w0 & (1UL << 0)) == 0) goto B76;
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B48;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterResourceBox(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B33:
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B11;
        if (w8 == 0) goto B38;
        if (x23 != 0) goto B42;
        goto B39;

    B38:
        UnresolvedCall();
        if (x23 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x24 == 0) goto B51;
        UnresolvedCall();
        goto B11;

    B45:
        UnresolvedCall();
        goto B52;

    B46:
        UnresolvedCall();
        goto B52;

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

    B53:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B71;
        goto B73;
        goto B71;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B71;
        goto B73;
        goto B71;
        goto B73;
        goto B71;
        goto B73;
        goto B71;
        goto B71;

    B71:
        goto B74;
        goto B73;

    B73:

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();

    B76:
        if (x20 == 0) goto B84;
        if (x9 == 0) goto B81;

    B79:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B79;

    B81:
        UnresolvedCall();
        goto B83;

    B82:

    B83:
        CallIndirect(x8);

    B84:
        if (x0 != 0) goto B86;
        return Result();

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ShopBaseItemData.Setting GenerateSetting(UserShopItemData item, DateTime serverDateTime)
    {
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);
        CrystalShop.Data.ShopBaseItemData.CommonBillingSetting(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B31;
        if (x20 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x20 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B13:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x24 == 0) goto B33;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B29;
        if (x20 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B25:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.PackDetailSetting>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B33;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B25;

    B29:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.ExtensionSetting>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B33;
        goto B32;

    B31:
        UnresolvedCall();
        CallConstructor<CrystalShop.Data.ShopBaseItemData.Setting>(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

}
