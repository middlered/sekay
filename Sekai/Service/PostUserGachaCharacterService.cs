// Sekai.Service.PostUserGachaCharacterService
namespace Sekai.Service;

class PostUserGachaCharacterService
{
    public PostUserGachaCharacterService()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask ExecuteAsync(int gachaId, UserGachaSelectCharacterRequest request, CancellationToken ct)
    {
        // Async MoveNext: 1356 bytes, 74 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserGachaCharacterApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1388 bytes total.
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

    private void OnFinishAPI(APICore<UserGachaSelectCharacterRequest, UserGachaSelectCharacterResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        TailCall(Sekai.UserDataManager.UpdateAll);

    B9:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public bool get_IsSuccess()
    {
        // cmp w8, #2
        return Result();
    }

    public UserGachaSelectCharacterResponse get_Response()
    {
        return Result();
    }

    private void set_Response(UserGachaSelectCharacterResponse value)
    {
        TailCall(Unresolved);
    }

}
