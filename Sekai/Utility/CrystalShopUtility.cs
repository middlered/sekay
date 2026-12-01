// Sekai.Utility.CrystalShopUtility
namespace Sekai.Utility;

class CrystalShopUtility
{
    public static string GetExpiredAtText(DateTime expiredAt)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        System.DateTime.op_Subtraction(/* … */);
        if (w9 == 0) goto B52;
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.GT) goto B53;

    B45:
        // cmp w0, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #2
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B40;
        if (x0 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B49:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B35;

    B52:
        UnresolvedCall();
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.LE) goto B45;

    B53:
        // cmp w0, #3
        if (ArmCondition.EQ) goto B56;
        // cmp w0, #4
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        goto B28;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B13:
        if (w8 == 0) goto B38;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B9:
        TailCall(Sekai.Utility.CrystalShopUtility.GetExpiredDayText);

    B56:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        if (x19 == 0) goto B40;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B31:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        WordingManager.GetFormat(/* … */);
        return Result();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string GetExpiredDayText(DateTime expiredAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.GetFormat(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterBillingShopItem[] GetMasterBillingShopItems(MasterBillingShopItemGroup masterBillingShopItemGroup)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x22 == 0) goto B14;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x19 == 0) goto B26;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x24, x8
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B34:
        // cmp x24, x8
        if (ArmCondition.HS) goto B27;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B33;
        goto B20;

    B14:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B16:
        if (w8 == 0) goto B23;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (x0 != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        UnresolvedCall();
    }

    public static bool HasEnableColorfulPassByTier(ColorfulPassTier tier)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B8;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterColorfulPassV2.ColorfulPassTier;
        // cmp w0, w19

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool HasGracePeriodColorfulPassByTier(ColorfulPassTier tier)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B6;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B13;
        _ = MasterColorfulPassV2.ColorfulPassTier;
        // cmp w0, w19
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool HasNewLiveMissionItem(List<ShopBaseItemData.Setting> viewData, ReadHistoryData readHistory, BillingShopItemType targetType)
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        goto B29;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x23 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B31;
        if (x9 == 0) goto B8;
        // cmp w8, w19
        if (ArmCondition.NE) goto B8;
        if (x21 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterLiveMissionPeriods(/* … */);
        if (x0 == 0) goto B34;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B36;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        goto B37;

    B31:
        UnresolvedCall();
        goto B37;

    B32:
        UnresolvedCall();
        goto B37;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B3;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
