// Sekai.Service.CustomMusicScorePublishedSearchByIdService
namespace Sekai.Service;

class CustomMusicScorePublishedSearchByIdService
{
    public CustomMusicScorePublishedSearchByIdService(string userCustomMusicScoreId)
    {
        CallConstructor<Service.ServiceBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<UserCustomMusicScorePublishedResponse> ExecuteAsync(bool showLoadingIndicator = false)
    {
        // Async MoveNext: 1716 bytes, 77 blocks, 24 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserCustomMusicScorePublishedSearchIdApi..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreBannedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDeletedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RemoveDeletedMusicScoreFromLocalCache x3
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreNotFoundException..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x3
        // Generated implementations: 3, 1828 bytes total.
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

    private void OnFinishAPI(APICore<EmptyRequest, CustomMusicScorePublishedSearchResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x1 == 0) goto B10;
        TailCall(Unresolved);

    B7:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        return;

    B10:
        if (x0 == 0) goto B12;
        Service.CustomMusicScorePublishedListResult.ConvertOfficialToUserResponse(/* … */);
        TailCall(Unresolved);

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

    private APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

}
