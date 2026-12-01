// Sekai.Service.MaterialExchangeDataService
namespace Sekai.Service;

class MaterialExchangeDataService
{
    public MaterialExchangeDataService()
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

    public UniTask Exchange(int id, int costGroupId, int count = 1, Action onFinish)
    {
        // Async MoveNext: 1376 bytes, 68 blocks, 26 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PutUserMaterialExchangeAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1408 bytes total.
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

    private void OnFinishExchangeAPI(APICore<EmptyRequest, UserExchangeResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B6:
        TailJumpIndirect(x2);

    B7:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 != 0) goto B6;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_IsSuccess()
    {
        // cmp w8, #2
        return Result();
    }

    public int[] get_ReleasedActionSetIds()
    {
        return Result();
    }

    private void set_ReleasedActionSetIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
