// Sekai.ExchangeShopCell.MultipleExchangeMeansCostViewData
namespace Sekai;

class ExchangeShopCell.MultipleExchangeMeansCostViewData
{
    public MultipleExchangeMeansCostViewData(MaterialExchangeMeansCostsData[] costsDataArray)
    {
        // Generated implementations: 1, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.GT) goto B15;
        if (w8 == 0) goto B18;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #1
        goto B16;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private ExchangeShopCell.MultipleExchangeMeansCostViewData.ExchangeCostType GetExchangeCostType(MaterialExchangeMeansCostsData[] meansCostsDataArray)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.GT) goto B6;
        if (w8 == 0) goto B8;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #1
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public ExchangeShopCell.MultipleExchangeMeansCostViewData.ExchangeCostType get_CostType()
    {
        return Result();
    }

    public ExchangeShopCell.CostViewData[] get_CostViewDataArray()
    {
        return Result();
    }

}
