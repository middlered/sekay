// Sekai.Service.MultiLiveDataService
namespace Sekai.Service;

class MultiLiveDataService
{
    public MultiLiveDataService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask LoadComboCutin(List<PlayerInfo> members)
    {
        // Async MoveNext: 1280 bytes, 70 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetMultiLiveComboCutinAPI..ctor x1
        // Async call: Sekai.GetMultiLiveComboCutinAPI.Setup x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1312 bytes total.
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

    private void OnFinishComboCutinReceiveAPI(APICore<EmptyRequest, UserMultiIngameCutins> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

}
