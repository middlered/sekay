// Sekai.Mysekai.Service.MysekaiMusicPlayEjectService
namespace Sekai.Mysekai.Service;

class MysekaiMusicPlayEjectService
{
    public MysekaiMusicPlayEjectService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask Execute(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId)
    {
        // Async MoveNext: 1400 bytes, 77 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PutUserMysekaiMusicPlayEjectApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiMusicPlayEjectRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserMysekaiMusicPlayEjectRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        TailCall(Sekai.UserDataManager.UpdateAll);

    B6:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

}
