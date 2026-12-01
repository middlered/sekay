// Sekai.Mysekai.Service.MysekaiHousingCompetition.BackNumberListService
namespace Sekai.Mysekai.Service.MysekaiHousingCompetition;

class BackNumberListService
{
    public BackNumberListService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<IReadOnlyList<UserMysekaiHousingCompetitionBackNumber>> ExecuteAsync(int mysekaiHousingCompetitionId)
    {
        // Async MoveNext: 1636 bytes, 81 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserMysekaiHousingCompetitionBackNumberListApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<EmptyRequest, UserMysekaiHousingCompetitionGetBackNumberListResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

}
