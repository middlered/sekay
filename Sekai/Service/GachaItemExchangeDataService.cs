// Sekai.Service.GachaItemExchangeDataService
namespace Sekai.Service;

class GachaItemExchangeDataService
{
    public GachaItemExchangeDataService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private APIErrorHandleActionAssign ErrorHandledExchange(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B10:
        return Result();

    B9:
        UnresolvedCall();
    }

    public UniTask Exchange(UserGachaCeilExchangeRequest request)
    {
        // Async MoveNext: 1348 bytes, 68 blocks, 26 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PutUserGachaCeilExchangeAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1380 bytes total.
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

    private void OnFinishExchangeAPI(APICore<UserGachaCeilExchangeRequest, UserGachaCeilExchangeResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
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

    public APICore<UserGachaCeilExchangeRequest, UserGachaCeilExchangeResponse> get_Param()
    {
        return Result();
    }

    private void set_Param(APICore<UserGachaCeilExchangeRequest, UserGachaCeilExchangeResponse> value)
    {
        TailCall(Unresolved);
    }

}
