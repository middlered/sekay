// Sekai.Service.CustomMusicScorePublishedSearchService
namespace Sekai.Service;

class CustomMusicScorePublishedSearchService
{
    public CustomMusicScorePublishedSearchService(MusicScoreSearchConditionRequest request)
    {
        CallConstructor<Service.ServiceBase>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public UniTask<CustomMusicScorePublishedListResult> ExecuteAsync(bool showLoadingIndicator = false, Action onInterruption)
    {
        // Async MoveNext: 1452 bytes, 71 blocks, 24 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserCustomMusicScorePublishedSearchApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1564 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<EmptyRequest, CustomMusicScorePublishedSearchListResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Service.CustomMusicScorePublishedListResult.BuildMergedList(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        TailCall(Unresolved);
    }

}
