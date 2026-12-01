// Sekai.Mysekai.Service.MysekaiConvertReceiveAPIService
namespace Sekai.Mysekai.Service;

class MysekaiConvertReceiveAPIService
{
    public MysekaiConvertReceiveAPIService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<UserResource[]> Execute(int slotId, int receiveConvertCount)
    {
        // Async MoveNext: 1380 bytes, 69 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiConvertReceiveApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiConvertReceiveRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1492 bytes total.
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

    private void OnFinishAPI(APICore<UserMysekaiConvertReceiveRequest, UserMysekaiConvertReceiveResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

}
