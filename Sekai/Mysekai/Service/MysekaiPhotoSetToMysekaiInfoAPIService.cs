// Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService
namespace Sekai.Mysekai.Service;

class MysekaiPhotoSetToMysekaiInfoAPIService
{
    public MysekaiPhotoSetToMysekaiInfoAPIService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    private UniTask ExecuteCoreAsync(Nullable<int> userMysekaiPhotoSeq)
    {
        // Async MoveNext: 1520 bytes, 81 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PatchUserMysekaiPhotoSetToMysekaiInfoApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiPhotoSetToMysekaiInfoRequest..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ExecuteReleaseAsync()
    {
        // Async MoveNext: 1104 bytes, 62 blocks, 28 conditional branches.
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ExecuteSettingAsync(int userMysekaiPhotoSeq)
    {
        // Async MoveNext: 1156 bytes, 62 blocks, 28 conditional branches.
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishAPI(APICore<UserMysekaiPhotoSetToMysekaiInfoRequest, SuiteUser> apiCore)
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
