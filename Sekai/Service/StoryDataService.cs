// Sekai.Service.StoryDataService
namespace Sekai.Service;

class StoryDataService
{
    public StoryDataService()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask<GetReleaseConditionAndEpisodeStatusAPI.Response> GetReleaseConditionsAndEpisodeStatusAsync()
    {
        // Async MoveNext: 1452 bytes, 76 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetReleaseConditionAndEpisodeStatusAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1840 bytes total.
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

    private void OnFinishSendLogAPI(APICore<UserStoryLogRequest, UserStoryLogResponse> apiCore, Action<APICore<UserStoryLogRequest, UserStoryLogResponse>> onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x1 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        if (x19 == 0) goto B9;

    B15:
        TailJumpIndirect(x3);

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x19 != 0) goto B15;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask SendLog(UserStoryLogSetting setting, Action<APICore<UserStoryLogRequest, UserStoryLogResponse>> onFinish, Action onInterruption)
    {
        // Async MoveNext: 2160 bytes, 114 blocks, 40 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserStoryLogAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserStoryLogRequest..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsFinishedAPI()
    {
        // cmp w8, #2
        return Result();
    }

}
