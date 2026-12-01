// Sekai.Service.PutUserRateChoiceGachaWishDataService
namespace Sekai.Service;

class PutUserRateChoiceGachaWishDataService
{
    public PutUserRateChoiceGachaWishDataService()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask ExecuteAsync(UserRateChoiceGachaWishRequest request, CancellationToken ct)
    {
        // Async MoveNext: 1348 bytes, 74 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserRateChoiceGachaWishApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserRateChoiceGachaWishRequest, UserRateChoiceGachaWishResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        TailCall(Sekai.UserDataManager.UpdateAll);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    public bool get_IsSuccess()
    {
        // cmp w8, #2
        return Result();
    }

    public UserRateChoiceGachaWishResponse get_Response()
    {
        return Result();
    }

    private void set_Response(UserRateChoiceGachaWishResponse value)
    {
        TailCall(Unresolved);
    }

}
