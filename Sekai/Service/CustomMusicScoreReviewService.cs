// Sekai.Service.CustomMusicScoreReviewService
namespace Sekai.Service;

class CustomMusicScoreReviewService
{
    public CustomMusicScoreReviewService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<bool> ExecuteAsync(string userCustomMusicScoreId, bool showLoadingIndicator = false)
    {
        // Async MoveNext: 1936 bytes, 88 blocks, 27 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserCustomMusicScorePublishedReviewApi..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreAlreadyReviewedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreBannedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDeletedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RemoveDeletedMusicScoreFromLocalCache x3
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreNotFoundException..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x4
        // Generated implementations: 3, 2048 bytes total.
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

    private void OnFinishAPI(APICore<EmptyRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        return;

    B8:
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B12;

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B12:
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

}
