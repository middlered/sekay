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
        // Async MoveNext: 1496 bytes, 79 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetReleaseConditionAndEpisodeStatusAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1888 bytes total.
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

    private void OnFinishSendLogAPI(APICore<UserStoryLogRequest, UserStoryLogResponse> apiCore, Action<APICore<UserStoryLogRequest, UserStoryLogResponse>> onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        if (x20 == 0) goto B9;

    B5:
        TailJumpIndirect(x3);

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x20 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask SendLog(UserStoryLogSetting setting, Action<APICore<UserStoryLogRequest, UserStoryLogResponse>> onFinish, Action onInterruption)
    {
        // Async MoveNext: 2176 bytes, 116 blocks, 44 conditional branches.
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
        // Generated implementations: 5, 2556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
