// Sekai.Mysekai.MysekaiSecretShopResourceItemModel
namespace Sekai.Mysekai;

class MysekaiSecretShopResourceItemModel
{
    public MysekaiSecretShopResourceItemModel(MasterMysekaiShop masterMysekaiShop)
    {
        // Generated implementations: 2, 148 bytes total.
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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B49;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B7;
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B50;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (w9 == 0) goto B14;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B15;

    B13:
        goto B16;

    B14:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B13;

    B15:

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterMysekaiShopCosts(/* … */);
        if (x0 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B22;
        if (x1 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B30;
        if (x1 == 0) goto B31;

    B28:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B34;
        goto B48;

    B30:
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B48;

    B34:
        if (x20 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        goto B38;

    B37:
        // cmp x22, x8
        if (ArmCondition.GE) goto B43;

    B38:
        if (x24 == 0) goto B48;
        // cmp w8, #0x29
        if (ArmCondition.NE) goto B37;
        MysekaiUserDataUtility.IsMaterialReceivableOverPossessionLimit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B37;

    B42:

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        UserDataManager.GetUserMysekaiShop(/* … */);
        if (x0 == 0) goto B46;
        goto B47;

    B46:

    B47:
        return Result();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int CalculateMaterialQuantityPerExchange(MasterResourceBox resourceBox)
    {
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B5;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;

    B5:
        if (x23 == 0) goto B11;
        // cmp w8, #0x29
        if (ArmCondition.NE) goto B4;
        MysekaiUserDataUtility.IsMaterialReceivableOverPossessionLimit(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B4;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool CanAfford(int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B41;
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

    B10:
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x21 == 0) goto B38;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        Mysekai.MysekaiSecretShopResourceItemModel.GetOwnedResourceCount(/* … */);
        if (x21 == 0) goto B39;
        // cmp x8, w0, sxtw
        if (ArmCondition.LE) goto B10;

    B27:
        if (x21 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x19 != 0) goto B42;
        return Result();

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B28;
        goto B35;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int GetOwnedResourceCount(MasterMysekaiShopCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #7
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        return Result();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = UserDataManager.CurrentTotalJewel;
        return Result();

    B13:
        // cmn w8, #3
        if (ArmCondition.HS) goto B15;
        return Result();

    B15:
        Mysekai.MysekaiSecretShopUtility.GetOwnedResourceItemCount(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public override int get_ConsumeJewelQuantity()
    {
        return Result();
    }

    public override bool get_IsAvailable()
    {
        // cmn w8, #1
        if (ArmCondition.EQ) goto B2;
        // cmp w8, w9
        return Result();

    B2:
        return Result();
    }

    public bool get_IsToolCategory()
    {
        // cmp w8, #1
        return Result();
    }

    public bool get_IsUnlimited()
    {
        // cmn w8, #1
        return Result();
    }

    public int get_MaterialQuantityPerExchange()
    {
        return Result();
    }

    public int get_RemainingExchangeCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 == 0) goto B6;
        TailCall(System.Math.Max);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(System.Math.Max);
    }

    public ResourceBoxDetail get_RepresentativeDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public override string get_ShopItemName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B9;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

}
