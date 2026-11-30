// Sekai.PaidVirtualLiveBuyConfirmDialogSetting
namespace Sekai;

class PaidVirtualLiveBuyConfirmDialogSetting
{
    public PaidVirtualLiveBuyConfirmDialogSetting()
    {
        TailCall(System.Object..ctor);
    }

    public MasterVirtualLiveReward GetArchiveReward()
    {
        // Generated implementations: 3, 132 bytes total.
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
        // cmp w9, #2
        if (ArmCondition.LO) goto B9;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B17;
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B29;
        if (x20 != 0) goto B38;
        goto B30;

    B9:
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B25;
        if (x20 != 0) goto B38;
        goto B26;

    B13:
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B33;
        if (x20 != 0) goto B38;
        goto B34;

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B19:
        if (w8 == 0) goto B41;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B37;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B37;

    B33:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B37:
        UnresolvedCall();

    B38:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B43:
        UnresolvedCall();
    }

    public int get_Amount()
    {
        return Result();
    }

    public BillingShopItemExchangeCostResourceType get_CostResourceType()
    {
        return Result();
    }

    public bool get_IsStreaming()
    {
        // cmp w8, #0
        return Result();
    }

    public PaidVirtualLiveType get_PaidVirtualLiveType()
    {
        return Result();
    }

    public int get_Price()
    {
        return Result();
    }

    public void set_Amount(int value)
    {
        return;
    }

    public void set_CostResourceType(BillingShopItemExchangeCostResourceType value)
    {
        return;
    }

    public void set_PaidVirtualLiveType(PaidVirtualLiveType value)
    {
        return;
    }

    public void set_Price(int value)
    {
        return;
    }

}
