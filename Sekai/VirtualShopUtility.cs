// Sekai.VirtualShopUtility
namespace Sekai;

class VirtualShopUtility
{
    public static bool CanExecuteBoothShopAction(VirtualBoothShopType target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B8;
        if (w19 != 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        TailCall(Sekai.VirtualShopUtility.IsOpenedAmulet);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        TailCall(Sekai.VirtualShopUtility.IsOpenedFortune);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        TailCall(Sekai.VirtualShopUtility.IsOpenedCollectionBox);

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    public static ScreenLayerVirtualLiveLobbyShrineOffice.PageType GetBootPageType(VirtualLiveLobbyIcon.IconType iconType)
    {
        // cmp w8, #3
        if (ArmCondition.HS) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterVirtualBoothShop GetBoothShopIn(MasterVirtualLive master, VirtualBoothShopType target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B16;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B14;
        if (x0 != 0) goto B8;

    B16:
        UnresolvedCall();

    B13:
        return Result();

    B14:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    public static MasterVirtualBoothShop GetBoothShopInCurrentVirtualLive(VirtualBoothShopType target)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B60;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B61;
        goto B20;

    B16:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B18:
        if (w8 == 0) goto B29;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B56:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B60:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;

    B61:
        if (x9 == 0) goto B20;
        if (x9 == 0) goto B65;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B7;
        goto B20;

    B65:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;

    B7:
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B24;
        if (x0 == 0) goto B20;

    B11:
        // cmp w20, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B25;
        if (x0 != 0) goto B11;

    B20:
        UnresolvedCall();

    B24:
        return Result();

    B25:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;
        goto B46;
    }

    public static List<MasterVirtualBoothShop> GetBoothShopsInCurrentVirtualLive()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B19;
        return Result();

    B11:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B13:
        if (w8 == 0) goto B22;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B24:
        UnresolvedCall();
    }

    public static List<MasterVirtualBoothShop> GetBoothShopsInCurrentVirtualLive(VirtualBoothShopType target)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B62:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B67;
        goto B40;

    B19:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B66:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;

    B67:
        if (x9 == 0) goto B40;
        if (x9 == 0) goto B71;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B7;
        goto B40;

    B71:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;

    B7:
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B40;
        if (x20 == 0) goto B33;
        goto B14;

    B13:
        if (x0 == 0) goto B40;

    B14:
        // cmp w21, w8
        if (ArmCondition.GE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B40;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w19
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B13;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B25:
        if (w8 == 0) goto B22;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:

    B32:
        return Result();

    B33:

    B34:
        // cmp w20, w8
        if (ArmCondition.GE) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B40;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B39;
        if (x0 != 0) goto B34;
        goto B40;

    B39:
        if (x0 != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public static ValueTuple<long, long> GetCollectionBoxValidateDate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B5;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 == 0) goto B13;
        goto B22;

    B5:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B7:
        if (w8 == 0) goto B25;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B21;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B15:
        if (w8 == 0) goto B29;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
    }

    public static MasterVirtualBoothShop GetGoodsBoothShopInCurrentVirtualLive()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualShopUtility.GetBoothShopsInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B11;
        if (w9 == 0) goto B6;
        if (x19 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B7:
        if (w10 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        return Result();
    }

    public static string GetItemName(MasterVirtualShopItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    private static string GetMasterName(VirtualBoothShopType shopType, int targetId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B40;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B11;
        if (w20 != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterVirtualShopList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B27;
        return Result();

    B11:
        LotteryGame.LotteryGameUtility.GetMasterOmikujiGroupOf(/* … */);
        if (x0 == 0) goto B42;
        return Result();

    B9:
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 == 0) goto B22;
        return Result();

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B15:
        if (w8 == 0) goto B25;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B42:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B44:
        if (w8 == 0) goto B38;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        goto B51;

    B22:
        UnresolvedCall();
        goto B28;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B27:
        UnresolvedCall();

    B28:
        System.String.Format(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B30:
        if (w8 == 0) goto B54;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:

    B51:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B40:
        UnresolvedCall();
    }

    public static Dictionary<int, ValueTuple<long, long>> GetValidateDateRangeTableOf(VirtualBoothShopType boothType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B37;
        // cmp w8, #1
        if (x20 == 0) goto B25;
        if (ArmCondition.LT) goto B35;
        goto B44;

    B43:
        // cmp w1, w8
        if (ArmCondition.GE) goto B35;

    B44:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        goto B13;

    B45:
        System.Math.Min(/* … */);
        if (x8 == 0) goto B37;
        System.Math.Max(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        // cmp w24, w8
        if (ArmCondition.GE) goto B43;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w19
        if (ArmCondition.NE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B49:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w9 != 0) goto B45;
        UnresolvedCall();
        goto B45;

    B25:
        if (ArmCondition.LT) goto B35;
        goto B52;

    B27:
        // cmp w22, w8
        if (ArmCondition.GE) goto B35;

    B52:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B36;
        // cmp w24, w8
        if (ArmCondition.LT) goto B31;
        goto B27;

    B35:
        return Result();

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B37:
        UnresolvedCall();
    }

    public static List<MasterVirtualShopItem> GetVirtualShopItemsOf(MasterVirtualBoothShop boothShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        _ = MasterVirtualBoothShop.BoothShopType;
        if (w0 == 0) goto B15;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterVirtualShop(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public static bool IsOpenVirtualShop(VirtualLiveLobbyIcon.IconType iconType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #5
        if (ArmCondition.EQ) goto B6;
        // cmp w19, #4
        if (ArmCondition.EQ) goto B7;
        // cmp w19, #3
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.VirtualShopUtility.IsOpenedCollectionBox);

    B7:
        TailCall(Sekai.VirtualShopUtility.IsOpenedAmulet);

    B6:
        TailCall(Sekai.VirtualShopUtility.IsOpenedFortune);

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    private static bool IsOpenedAmulet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        VirtualShopUtility.GetGoodsBoothShopInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B16;
        VirtualShopUtility.GetValidateDateRangeTableOf(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        _ = MasterVirtualBoothShop.BoothShopType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B7:
        if (w8 == 0) goto B19;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.IsWithinCurrentTime(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        UnresolvedCall();
    }

    private static bool IsOpenedCollectionBox()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B73;
        if (w8 == 0) goto B74;

    B71:
        if ((w8 & (1UL << 0)) == 0) goto B75;

    B72:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B76;
        goto B36;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B72;

    B75:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;

    B76:
        if (x9 == 0) goto B36;
        if (x9 == 0) goto B80;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B36;

    B80:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;

    B6:
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B82;
        if (x1 != 0) goto B84;
        goto B15;

    B12:

    B13:
        return Result();

    B82:
        UnresolvedCall();
        if (x1 != 0) goto B84;

    B15:
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B84:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B23;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 == 0) goto B24;
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        TimeUtility.IsWithinCurrentTime(/* … */);
        return Result();

    B23:
        return Result();

    B24:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B26:
        if (w8 == 0) goto B34;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B36:
        UnresolvedCall();
    }

    private static bool IsOpenedFortune()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B16;
        VirtualShopUtility.GetValidateDateRangeTableOf(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        _ = MasterVirtualBoothShop.BoothShopType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B7:
        if (w8 == 0) goto B19;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.IsWithinCurrentTime(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        UnresolvedCall();
    }

    public static void OpenTimeOverDialog(VirtualBoothShopType target, Action onClickOk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (w20 == 0) goto B18;
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B12;

    B3:
        VirtualShopUtility.GetMasterName(/* … */);
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B14;
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B18:
        VirtualShopUtility.GetGoodsBoothShopInCurrentVirtualLive(/* … */);
        if (x0 != 0) goto B3;

    B12:
        VirtualShopUtility.GetMasterName(/* … */);
        if (w8 != 0) goto B5;
        goto B4;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask<bool> ShowExchangeConfirmDialogAsync(VirtualLiveShopCell.ViewData viewData, Action onUpdateUserAvatar)
    {
        // Async MoveNext: 1796 bytes, 114 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.MasterDataManager.GetMasterResourceBox x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIPartsItemThumbnail.SetupCountText x1
        // Async call: Sekai.VirtualLiveShopExchangeConfirmDialog.SetUp x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 4, 1936 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> ShowUseJwelConfirmDialogAsync(int cost, string message, string positiveWordKey, Action onPositive)
    {
        // Async MoveNext: 1360 bytes, 68 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UseJewelConfirmDialog.Refresh x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool TryGetPeriodRelatedVirtualShopTimeRangeTo(MasterVirtualLive master, VirtualBoothShopType boothType, out ValueTuple<long, long> timeRange)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        _ = MasterDataManager.VirtualBoothShops;
        if (x0 == 0) goto B39;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B39;
        // cmp w8, #1
        if (x22 == 0) goto B28;
        if (ArmCondition.LT) goto B38;
        goto B47;

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B41;

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B15;

    B48:
        System.Math.Min(/* … */);
        if (x8 == 0) goto B39;
        System.Math.Max(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        // cmp w26, w8
        if (ArmCondition.GE) goto B8;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B39;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w20
        if (ArmCondition.NE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B39;
        // cmp w8, w9
        if (ArmCondition.NE) goto B20;

    B20:
        if (x21 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B51:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w9 != 0) goto B48;
        UnresolvedCall();
        goto B48;

    B28:
        if (ArmCondition.LT) goto B38;
        goto B54;

    B30:
        // cmp w22, w8
        if (ArmCondition.GE) goto B40;

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B39;
        _ = MasterVirtualBoothShop.BoothShopType;
        // cmp w0, w20
        if (ArmCondition.EQ) goto B43;
        // cmp w25, w8
        if (ArmCondition.LT) goto B34;
        goto B30;

    B38:
        if (x21 != 0) goto B42;

    B39:
        UnresolvedCall();

    B40:

    B41:
        if (x21 == 0) goto B39;

    B42:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        return Result();

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public static bool TryGetUserVirtualShop(int virtualShopId, out UserVirtualShop userVirtualShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

}
