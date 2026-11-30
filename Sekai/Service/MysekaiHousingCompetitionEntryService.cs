// Sekai.Service.MysekaiHousingCompetitionEntryService
namespace Sekai.Service;

class MysekaiHousingCompetitionEntryService
{
    public MysekaiHousingCompetitionEntryService(int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, Nullable<long> mysekaiOwnerUserSubmittedAt, bool isBackNumber)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public UniTask<SubmissionEntryRequestResultData> ExecuteAsync()
    {
        // Async MoveNext: 1932 bytes, 95 blocks, 34 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiHousingCompetitionMysekaiOwnerEntryApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmissionEntryRequestResultData..ctor x3
        // Async call: Sekai.Service.MysekaiHousingCompetitionEntryService.IsOutOfTerm x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2044 bytes total.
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

    private bool IsOutOfTerm(string errorCode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

    private void OnFinishAPI(APICore<UserMysekaiHousingCompetitionEntryRequest, UserMysekaiHousingCompetitionEntryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B7:
        return Result();

    B8:
        return Result();
    }

}
