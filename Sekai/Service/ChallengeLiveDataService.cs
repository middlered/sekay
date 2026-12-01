// Sekai.Service.ChallengeLiveDataService
namespace Sekai.Service;

class ChallengeLiveDataService
{
    public ChallengeLiveDataService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private void OnFinishedAPI(APICore<EmptyRequest, UserChallengeLiveReceiveSelectRewardResponse> param)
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

    public UniTask SelectReward(int selectRewardId)
    {
        // Async MoveNext: 1256 bytes, 67 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserChallengeLiveReceiveSelectRewardAPI..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public APICore<EmptyRequest, UserChallengeLiveReceiveSelectRewardResponse> get_Param()
    {
        return Result();
    }

    private void set_Param(APICore<EmptyRequest, UserChallengeLiveReceiveSelectRewardResponse> value)
    {
        TailCall(Unresolved);
    }

}
