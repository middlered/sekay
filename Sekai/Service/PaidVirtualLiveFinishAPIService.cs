// Sekai.Service.PaidVirtualLiveFinishAPIService
namespace Sekai.Service;

class PaidVirtualLiveFinishAPIService
{
    public PaidVirtualLiveFinishAPIService()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask<UserVirtualLiveUpdateResponse> ExecuteFinishAPI(int paidVirtualLiveId, Nullable<int> streamingLiveChapterId)
    {
        // Async MoveNext: 1484 bytes, 74 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PutUserPaidVirtualLiveScheduleAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserVirtualLiveUpdateRequest..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Guid.NewGuid x1
        // Async call: System.String.Format x1
        // Generated implementations: 3, 1596 bytes total.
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
        return Result();
    }

    private void OnFinishedAPI(APICore<UserVirtualLiveUpdateRequest, UserVirtualLiveUpdateResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

}
