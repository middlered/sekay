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
        if (w8 == 0) goto B48;
        if (x1 != 0) goto B56;
        goto B49;

    B9:
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B25;
        if (x20 != 0) goto B47;
        goto B26;

    B13:
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B52;
        if (x1 != 0) goto B56;
        goto B53;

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
        if (x20 != 0) goto B47;

    B26:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        goto B57;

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

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B56;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B55;

    B52:
        UnresolvedCall();
        if (x1 != 0) goto B56;

    B53:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B55:
        UnresolvedCall();

    B56:

    B57:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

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
