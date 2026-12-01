// Sekai.Service.BillingExchangeItemStatusDataService
namespace Sekai.Service;

class BillingExchangeItemStatusDataService
{
    public BillingExchangeItemStatusDataService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<UserBillingShopItemStatusResponse> Load(long userId, Action<APICore<EmptyRequest, UserBillingShopItemStatusResponse>> onFinish)
    {
        // Async MoveNext: 1296 bytes, 68 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserBillingExchangeItemStatusApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishApi(APICore<EmptyRequest, UserBillingShopItemStatusResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

}
