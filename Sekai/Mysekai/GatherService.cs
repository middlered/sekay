// Sekai.Mysekai.GatherService
namespace Sekai.Mysekai;

class GatherService
{
    public GatherService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask Execute(PostUserMysekaiGatherApi gatherAPI, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1276 bytes, 69 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Execute(PostUserMysekaiTutorialGatherApi gatherAPI, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1276 bytes, 69 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishPostMysekaiGatherAPI(APICore<UserMysekaiHarvestGatherRequest, SuiteUser> apicore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UserDataManager.UpdateAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestUserEventData>(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public GatherService.ExecuteStatus get_CurrentStatus()
    {
        return Result();
    }

    private void set_CurrentStatus(GatherService.ExecuteStatus value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 6.
}
