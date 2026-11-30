// Sekai.Mysekai.Service.MysekaiPhotoAPIService
namespace Sekai.Mysekai.Service;

class MysekaiPhotoAPIService
{
    public MysekaiPhotoAPIService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask ExecuteAsync(int mysekaiPhotoFilmId, int seq, string encodePhotoTexture)
    {
        // Async MoveNext: 1548 bytes, 82 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiPhotoApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiPhotoSaveRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserMysekaiPhotoSaveRequest, SuiteUser> apiCore)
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

    private void OnInterruption()
    {
        return;
    }

}
