// Sekai.MasterBillingShopItemExchangeCost
namespace Sekai;

class MasterBillingShopItemExchangeCost
{
    public MasterBillingShopItemExchangeCost()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public BillingShopItemExchangeCostResourceType get_CostResourceType()
    {
        return Result();
    }

    private void set_CostResourceType(BillingShopItemExchangeCostResourceType value)
    {
        return;
    }

}
