// Sekai.StreamingLive.TicketShop.LiveTicketExchangeService
namespace Sekai.StreamingLive.TicketShop;

class LiveTicketExchangeService
{
    public LiveTicketExchangeService(Action<int, UserVirtualShopResponse> onSuccessTicketExchange, Action onFailedTicketExchange)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void ExecuteTicketExchangeAPI(int virtualShopId, int virtualShopItemId, ResourceType costResourceType)
    {
        // Generated implementations: 2, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserVirtualShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

}
