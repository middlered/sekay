// Sekai.Mysekai.MysekaiTreasureBoxSpawnService
namespace Sekai.Mysekai;

class MysekaiTreasureBoxSpawnService
{
    public MysekaiTreasureBoxSpawnService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask Execute(PatchUserMysekaiSpawnApi patchUserMysekaiSpawnApi)
    {
        // Async MoveNext: 1216 bytes, 66 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1248 bytes total.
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

    private void OnFinishPatchSpawnAPI(APICore<UserMysekaiHarvestSpawnRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B7;
        TailCall(Sekai.UserDataManager.UpdateAll);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public MysekaiTreasureBoxSpawnService.ExecuteStatus get_CurrentStatus()
    {
        return Result();
    }

    private void set_CurrentStatus(MysekaiTreasureBoxSpawnService.ExecuteStatus value)
    {
        return;
    }

}
