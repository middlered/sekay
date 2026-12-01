// Sekai.Mysekai.RecoverStamina
namespace Sekai.Mysekai;

class RecoverStamina
{
    public RecoverStamina()
    {
        TailCall(Sekai.Service.ServiceBase..ctor);
    }

    public UniTask Execute(PostUserMysekaiBoostStaminaRecoveryApi postUserMysekaiHarvestApi)
    {
        // Async MoveNext: 1436 bytes, 85 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Mysekai.StaminaData..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1468 bytes total.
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

    private void OnFinishPostMysekaiRecoverBoostStaminaAPI(APICore<UserMysekaiStaminaRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UserDataManager.UpdateAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestUserEventData>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Publish(/* … */);
        TailCall(Sekai.Mysekai.RecoverStamina.ShowCompleteRecoverBoostDialog);

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void ShowCompleteRecoverBoostDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B9:
        UnresolvedCall();
    }

    public RecoverStamina.ExecuteStatus get_CurrentStatus()
    {
        return Result();
    }

    private void set_CurrentStatus(RecoverStamina.ExecuteStatus value)
    {
        return;
    }

}
