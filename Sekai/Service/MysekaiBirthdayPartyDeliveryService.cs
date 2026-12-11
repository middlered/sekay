// Sekai.Service.MysekaiBirthdayPartyDeliveryService
namespace Sekai.Service;

class MysekaiBirthdayPartyDeliveryService
{
    public MysekaiBirthdayPartyDeliveryService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<UserBirthdayPartyDeliveryResponse> ExecuteAPI(int birthdayPartyId, int consumedCostCount, CancellationToken ct)
    {
        // Async MoveNext: 1556 bytes, 79 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserMysekaiBirthdayPartyDeliveryApi..ctor x1
        // Async call: Sekai.ApiData.UserBirthdayPartyDeliveryRequest..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1668 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserBirthdayPartyDeliveryRequest, UserBirthdayPartyDeliveryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnInterruptionAPI()
    {
        return;
    }

}
