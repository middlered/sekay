// Sekai.Service.MusicScoreSaveDraftGetService
namespace Sekai.Service;

class MusicScoreSaveDraftGetService
{
    public MusicScoreSaveDraftGetService()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<UserCustomMusicScoreDraftListResponse> ExecuteAsync()
    {
        // Async MoveNext: 1504 bytes, 76 blocks, 26 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetUserCustomMusicScoreDraftApi..ctor x1
        // Async call: Sekai.Service.ServiceBase.Check x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1616 bytes total.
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
        return Result();
    }

    private void OnFinishAPI(APICore<EmptyRequest, UserCustomMusicScoreDraftListResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        return;
    }

}
