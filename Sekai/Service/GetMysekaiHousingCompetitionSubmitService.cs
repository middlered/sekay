// Sekai.Service.GetMysekaiHousingCompetitionSubmitService
namespace Sekai.Service;

class GetMysekaiHousingCompetitionSubmitService
{
    public GetMysekaiHousingCompetitionSubmitService(string submitId, bool isBackNumber)
    {
        CallConstructor<Service.ServiceBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private MysekaiHousingCompetitionSubmitData CreateSubmitData(UserMysekaiHousingCompetitionIdSearchResponse response)
    {
        if (x1 == 0) goto B2;
        CallConstructor<Mysekai.MysekaiHousingCompetitionSubmitData>(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public UniTask<SubmissionGetRequestResultData> ExecuteAsync()
    {
        // Async MoveNext: 2180 bytes, 100 blocks, 33 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserMysekaiHousingCompetitionApi..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmissionGetRequestResultData..ctor x6
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmitData..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x4
        // Generated implementations: 3, 2292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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

    private void OnFinishAPI(APICore<EmptyRequest, UserMysekaiHousingCompetitionIdSearchResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B6;

    B5:

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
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
        UnresolvedCall();
    }

}
