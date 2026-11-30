// Sekai.Service.MysekaiHousingCompetitionSubmitService
namespace Sekai.Service;

class MysekaiHousingCompetitionSubmitService
{
    public MysekaiHousingCompetitionSubmitService(SubmitRequestData submitRequestData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UniTask<SubmitRequestResultType> ExecuteAsync()
    {
        // Async MoveNext: 2232 bytes, 125 blocks, 43 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserMysekaiHousingCompetitionApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest..ctor x1
        // Async call: Sekai.DialogUtility.ShowReturnToTitleDialogByDayChange x1
        // Async call: Sekai.Extensions.Texture2DExtensions.EncodeToBase64 x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetFixedHomesitePhenomenaId x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.TimeUtility.IsDateChange x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x2
        // Generated implementations: 3, 2344 bytes total.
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

    private void OnFinishAPI(APICore<UserMysekaiHousingCompetitionSubmitRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UserDataManager.UpdateAll(/* … */);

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

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B7:
        return Result();

    B8:
        return Result();
    }

}
