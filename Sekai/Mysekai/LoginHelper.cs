// Sekai.Mysekai.LoginHelper
namespace Sekai.Mysekai;

class LoginHelper
{
    public LoginHelper()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask<UserMysekaiResponse> Execute()
    {
        // Async MoveNext: 2504 bytes, 140 blocks, 51 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.APIExecutor.get_Instance x2
        // Async call: Sekai.Api.PostUserMysekaiApi..ctor x1
        // Async call: Sekai.Api.PostUserMysekaiTutorialApi..ctor x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.CreateTutorialMysekaiResponse x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.Initialize x1
        // Async call: Sekai.Mysekai.MysekaiTutorialUtility.get_RequireTutorial x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 3272 bytes total.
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

    private void OnFinishPostMysekaiTutorialAPI(APICore<EmptyRequest, UserMysekaiTutorialPostResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        UserDataManager.UpdateAll(/* … */);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        Mysekai.MysekaiTutorialManager.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        UserDataManager.UpdateMysekaiTodayPhenomena(/* … */);
        goto B16;

    B15:

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public LoginHelper.ExecuteStatus get_CurrentStatus()
    {
        return Result();
    }

    private void set_CurrentStatus(LoginHelper.ExecuteStatus value)
    {
        return;
    }

}
