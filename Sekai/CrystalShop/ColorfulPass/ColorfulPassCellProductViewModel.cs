// Sekai.CrystalShop.ColorfulPass.ColorfulPassCellProductViewModel
namespace Sekai.CrystalShop.ColorfulPass;

class ColorfulPassCellProductViewModel
{
    public ColorfulPassCellProductViewModel(MasterBillingShopItem masterBillingShopItem, int price, IReadOnlyList<UserOfflineEvent> userOfflineEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CrystalShop.ColorfulPass.ColorfulPassCellProductViewModel.GetColorfulPassId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = MasterColorfulPassV2.ColorfulPassTier;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private IEnumerable<ResourceBoxDetail> CollectColorfulPassResourceDetails(MasterBillingShopItem masterBillingShopItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public string GetBackgroundAssetBundleFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        return Result();
    }

    private int GetColorfulPassId(MasterBillingShopItem masterBillingShopItem)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.ColorfulPass.ColorfulPassCellProductViewModel.CollectColorfulPassResourceDetails(/* … */);
        if (x19 == 0) goto B6;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public string GetContinuousGracePeriodAtText()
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
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        System.DateTime.op_Subtraction(/* … */);
        if (w9 == 0) goto B52;
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.GT) goto B53;

    B44:
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #2
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B39;
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B48:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        goto B38;

    B52:
        UnresolvedCall();
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.LE) goto B44;

    B53:
        // cmp w0, #3
        if (ArmCondition.EQ) goto B56;
        // cmp w0, #4
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        goto B31;

    B21:
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.TimeSpan.Days;
        UnresolvedCall();
        if (x19 == 0) goto B39;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B16:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B38;

    B56:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if (x19 == 0) goto B39;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B34:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:
        WordingManager.GetFormat(/* … */);
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetExpiredAtText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B9;
        _ = UserColorfulPassV2.IsUnPurchased;
        if (w0 == 0) goto B6;
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Utility.CrystalShopUtility.GetExpiredAtText);

    B9:
        UnresolvedCall();
    }

    public Nullable<int> GetLimitedFirstBonusJewelCount()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CrystalShop.ColorfulPass.ColorfulPassCellProductViewModel.CollectColorfulPassResourceDetails(/* … */);
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public string GetPriceText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public bool HasContinuousGracePeriodColorfulPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Utility.CrystalShopUtility.HasGracePeriodColorfulPassByTier(/* … */);
        return Result();
    }

    public bool HasEnableColorfulPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Utility.CrystalShopUtility.HasEnableColorfulPassByTier(/* … */);
        return Result();
    }

    public bool IsProductPage()
    {
        return Result();
    }

    public bool ShowsContinuousGracePeriodBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        ColorfulPassTierExtensions.IsHighTier(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B13;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return Result();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.IsWithinCurrentTime(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public int get_ColorfulPassId()
    {
        return Result();
    }

    public int get_ContinuousBuyHighTierCount()
    {
        return Result();
    }

    public Nullable<DateTime> get_ExpiredAt()
    {
        return Result();
    }

    public MasterBillingShopItem get_MasterBillingShopItem()
    {
        return Result();
    }

    public MasterColorfulPassV2 get_MasterColorfulPassV2()
    {
        return Result();
    }

    public int get_Price()
    {
        return Result();
    }

    public Nullable<ColorfulPassTier> get_Tier()
    {
        return Result();
    }

    public IReadOnlyList<UserOfflineEvent> get_UserOfflineEvents()
    {
        return Result();
    }

}
