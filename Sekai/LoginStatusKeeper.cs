// Sekai.LoginStatusKeeper
namespace Sekai;

class LoginStatusKeeper
{
    public LoginStatusKeeper()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);
    }

    private float GetPollingSec()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #7
        if (ArmCondition.HI) goto B12;
        // tst w9, w10
        if (ArmCondition.NE) goto B7;
        // tst w9, w10
        if (ArmCondition.EQ) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        goto B14;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        goto B14;

    B9:
        // cmp w8, #6
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        goto B14;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;

    B14:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void KeepStatus()
    {
        TailCall(Sekai.UserInformationUtility.UpdateLoginStatus);
    }

    private UniTask PollingInviteRequestAsync()
    {
        // Async MoveNext: 1216 bytes, 80 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.LoginStatusKeeper.GetPollingSec x1
        // Async call: Sekai.UserInformationUtility.UpdateLoginStatus x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Run(LoginStatus loginStatus, bool executeImmediate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B4;
        UserInformationUtility.UpdateLoginStatus(/* … */);

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask StopAsync()
    {
        // Async MoveNext: 1124 bytes, 69 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Generated implementations: 3, 1432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public LoginStatus get_TargetLoginStatus()
    {
        return Result();
    }

    private void set_TargetLoginStatus(LoginStatus value)
    {
        return;
    }

}
