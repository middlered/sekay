// Sekai.Service.CustomMusicScorePublishedSearchAuthorService
namespace Sekai.Service;

class CustomMusicScorePublishedSearchAuthorService
{
    public CustomMusicScorePublishedSearchAuthorService(long authorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Service.ServiceBase>(/* … */);
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    public UniTask<ValueTuple<IEnumerable<UserCustomMusicScorePublishedResponse>, UserFriendProfile>> ExecuteAsync(bool showLoadingIndicator = false)
    {
        // Async MoveNext: 1868 bytes, 87 blocks, 27 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserCustomMusicScorePublishedSearchAuthorApi..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreAuthorNotFoundException..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 3, 1980 bytes total.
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

    private void OnFinishAPI(APICore<EmptyRequest, UserCustomMusicScorePublishedListAuthorResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        TailCall(Unresolved);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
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

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

}
