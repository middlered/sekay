// Sekai.Service.AllOfflineEventService
namespace Sekai.Service;

class AllOfflineEventService
{
    public AllOfflineEventService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<IReadOnlyList<UserOfflineEvent>> ExecuteReceiveAPI(CancellationToken ct)
    {
        // Async MoveNext: 1484 bytes, 76 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserAllOfflineEventApi..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1596 bytes total.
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

    private void OnFinishAPI(APICore<EmptyRequest, UserOfflineEventResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnInterruptionAPI()
    {
        return;
    }

}
