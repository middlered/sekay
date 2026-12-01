// Sekai.MultiCostExchangeConfirmData
namespace Sekai;

class MultiCostExchangeConfirmData
{
    public MultiCostExchangeConfirmData(MasterMaterialExchange masterMaterialExchange, MasterResourceBox resourceBox, MultiCostExchangeConfirmData.CostData[] costDatas, int remainingExchangeCount)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B3;
        // cmp w8, #0
        if (x20 == 0) goto B3;
        MultiCostExchangeConfirmData.CreatePackDetail(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private UserResource[] CreatePackDetail(ResourceBoxDetail[] details)
    {
        // Generated implementations: 1, 104 bytes total.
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
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.Utility.UserResourceUtility.DistinctBySameCostume);
    }

    public bool get_CanExchange()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

    public MultiCostExchangeConfirmData.CostData[] get_CostDatas()
    {
        return Result();
    }

    public bool get_EnableExchangeLimit()
    {
        return Result();
    }

    public int get_EnableMaxExchangeCount()
    {
        _ = MultiCostExchangeConfirmData.MaxExchangeCount;
        // cmp w20, #1
        if (ArmCondition.NE) goto B2;
        // cmp w0, w8

    B2:
        return Result();
    }

    public bool get_IsDisplayQuantity()
    {
        return Result();
    }

    public MasterMaterialExchange get_MasterMaterialExchange()
    {
        return Result();
    }

    private int get_MaxExchangeCount()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType>);
    }

    public UserResource[] get_PackDetails()
    {
        return Result();
    }

    public int get_RemainingExchangeCount()
    {
        return Result();
    }

    public MasterResourceBox get_ResourceBox()
    {
        return Result();
    }

}
