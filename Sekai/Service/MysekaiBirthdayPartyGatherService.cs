// Sekai.Service.MysekaiBirthdayPartyGatherService
namespace Sekai.Service;

class MysekaiBirthdayPartyGatherService
{
    public MysekaiBirthdayPartyGatherService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private UniTask<UserBirthdayPartyGatherResponse> ExecuteAPI(UserBirthdayPartyGatherRequest request, CancellationToken ct)
    {
        // Async MoveNext: 1412 bytes, 74 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserMysekaiBirthdayPartyGatherApi..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1524 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<UserBirthdayPartyGatherResponse> ExecuteGather(MasterBirthdayParty[] birthdayParties, IReadOnlyList<MysekaiDropItemModel> gatherItems, CancellationToken ct)
    {
        // Async MoveNext: 2260 bytes, 95 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.ApiData.UserBirthdayPartyGatherRequest..ctor x1
        // Async call: Sekai.Service.MysekaiBirthdayPartyGatherService.ExecuteAPI x1
        // Async call: Sekai.Service.MysekaiBirthdayPartyGatherService.<>c__DisplayClass2_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x6
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 12, 4144 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserBirthdayPartyGatherRequest, UserBirthdayPartyGatherResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);
        return;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
