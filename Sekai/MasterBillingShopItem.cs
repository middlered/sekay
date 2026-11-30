// Sekai.MasterBillingShopItem
namespace Sekai;

class MasterBillingShopItem
{
    public MasterBillingShopItem()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsWithinTime(long currentTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 != 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 == 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.TimeUtility.IsWithinTime);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public DateTime get_EndDateTime()
    {
        return Result();
    }

    public BillableLimitType get_LimitType()
    {
        return Result();
    }

    public BillablePurchaseOptionType get_PurchaseOptionType()
    {
        return Result();
    }

    public BillableLimitResetIntervalType get_ResetIntervalType()
    {
        return Result();
    }

    public SaleType get_SaleType()
    {
        return Result();
    }

    public DateTime get_StartDateTime()
    {
        return Result();
    }

    public BillingShopItemType get_Type()
    {
        return Result();
    }

    private void set_EndDateTime(DateTime value)
    {
        return;
    }

    private void set_LimitType(BillableLimitType value)
    {
        return;
    }

    private void set_PurchaseOptionType(BillablePurchaseOptionType value)
    {
        return;
    }

    private void set_ResetIntervalType(BillableLimitResetIntervalType value)
    {
        return;
    }

    private void set_SaleType(SaleType value)
    {
        return;
    }

    private void set_StartDateTime(DateTime value)
    {
        return;
    }

    private void set_Type(BillingShopItemType value)
    {
        return;
    }

}
