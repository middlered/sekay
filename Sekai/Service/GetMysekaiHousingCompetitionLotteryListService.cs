// Sekai.Service.GetMysekaiHousingCompetitionLotteryListService
namespace Sekai.Service;

class GetMysekaiHousingCompetitionLotteryListService
{
    public GetMysekaiHousingCompetitionLotteryListService(int mysekaiHousingCompetitionId, bool isLottery)
    {
        CallConstructor<Service.ServiceBase>(/* … */);
        return Result();
    }

    public UniTask<LotteryResultRequestResultData> ExecuteAsync()
    {
        // Async MoveNext: 1808 bytes, 88 blocks, 30 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserMysekaiHousingCompetitionListApi..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultRequestResultData..ctor x3
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionLotteryListService.IsOutOfTerm x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1920 bytes total.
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

    private bool IsOutOfTerm(string errorCode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

    private void OnFinishAPI(APICore<EmptyRequest, UserMysekaiHousingCompetitionGetResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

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

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B10:
        return Result();

    B7:
        UnresolvedCall();
    }

}
