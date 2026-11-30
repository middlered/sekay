// Sekai.Service.DeckEditDataService
namespace Sekai.Service;

class DeckEditDataService
{
    public DeckEditDataService()
    {
        TailCall(System.Object..ctor);
    }

    public PutUserDeckAPI CreatePutUserDeckAPI(PutUserDeckRequest userDeckRequest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PutUserDeckAPI>(/* … */);
        return Result();
    }

    public bool IsValidRequest(PutUserDeckRequest userDeckRequest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // cmp w8, #0
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnFinishDeckAPI(APICore<PutUserDeckRequest, UserDeckResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B6:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

    public UniTask<bool> PutDeckAPI(PutUserDeckRequest userDeckRequest, Action onSuccessSaveDeck)
    {
        // Async MoveNext: 1340 bytes, 65 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PutUserDeckAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1464 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
