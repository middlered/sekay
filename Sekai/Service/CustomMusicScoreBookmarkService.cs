// Sekai.Service.CustomMusicScoreBookmarkService
namespace Sekai.Service;

class CustomMusicScoreBookmarkService
{
    public CustomMusicScoreBookmarkService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask ExecuteAsync(string userCustomMusicScoreId)
    {
        // Async MoveNext: 1912 bytes, 92 blocks, 31 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserCustomMusicScoreBookmarkApi..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreBannedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDeletedException..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RemoveDeletedMusicScoreFromLocalCache x3
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreNotFoundException..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x3
        // Generated implementations: 3, 1944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        TailCall(Sekai.UserDataManager.UpdateAll);

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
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
