// Sekai.Mysekai.Service.MysekaiShopExchangeAPIService
namespace Sekai.Mysekai.Service;

class MysekaiShopExchangeAPIService
{
    public MysekaiShopExchangeAPIService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<List<UserResource>> ExecuteAsync(int mysekaiShopId, int count)
    {
        // Async MoveNext: 1372 bytes, 69 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiShopExchangeApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiShopExchangeRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserMysekaiShopExchangeRequest, UserMysekaiShopExchangeResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

}
