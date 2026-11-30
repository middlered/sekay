// Sekai.MultiCostExchangeConfirmData.CostData
namespace Sekai;

class MultiCostExchangeConfirmData.CostData
{
    public CostData(MasterMaterialExchangeCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        // cmp w0, w8
        if (w8 == 0) goto B5;
        // cmp w8, #1
        goto B6;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void UpdateExchangeCount(int exchangeCount)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

}
