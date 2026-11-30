// Sekai.CommonTicketExchangeConfirmDialog.ViewData
namespace Sekai;

class CommonTicketExchangeConfirmDialog.ViewData
{
    public ViewData(MasterMaterialExchange masterMaterialExchange, MasterResourceBox masterResourceBox, string costIconName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B2;
        CommonTicketExchangeConfirmDialog.ViewData.CreatePackDetail(/* … */);
        TailCall(Unresolved);

    B2:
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

    public string get_CostIconName()
    {
        return Result();
    }

    public MasterMaterialExchange get_MasterMaterialExchange()
    {
        return Result();
    }

    public MasterResourceBox get_MasterResourceBox()
    {
        return Result();
    }

    public UserResource[] get_PackDetails()
    {
        return Result();
    }

}
