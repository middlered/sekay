// Sekai.Core.VirtualLive.SoloPlayController
namespace Sekai.Core.VirtualLive;

class SoloPlayController
{
    public SoloPlayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = Core.VirtualLive.VirtualLiveConfig.ItemCommitIntervalSec;
        TailCall(System.Object..ctor);
    }

    public void ExecuteCheerMessageAPI(VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecuteArchiveCheerMessageAPI);

    B4:
        if (x5 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void ExecuteCheerPointAPI(bool isForce = false)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Core.VirtualLive.VirtualLiveAPIManager.ExecuteArchiveCheerPointAPI(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void FinishVirtualLive(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #3
        if (ArmCondition.NE) goto B7;

    B5:
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        return;

    B7:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecuteArchiveFinishAPI);

    B11:
        UnresolvedCall();
    }

    public void FinishVirtualLive()
    {
        TailCall(Sekai.Core.VirtualLive.SoloPlayController.FinishVirtualLive);
    }

    public void LeaveLive(Action onFinished)
    {
        // cmp w8, #3
        if (ArmCondition.NE) goto B3;
        if (x1 == 0) goto B4;
        TailJumpIndirect(x2);

    B3:
        TailCall(Sekai.Core.VirtualLive.SoloPlayController.FinishVirtualLive);

    B4:
        return;
    }

    public void SendAction(ActionParam action)
    {
        return;
    }

    public void SendMessageItem(VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        return;
    }

    public void Setup(VirtualLiveController controller)
    {
        UnresolvedCall();
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void StartVirtualLive(Action onError)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UserDataManager.GetArchiveVirtualLiveStatus(/* … */);
        if (x0 == 0) goto B12;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B6:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        Core.VirtualLive.VirtualLiveAPIManager.ExecuteArchiveStartAPI(/* … */);
        return;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Update()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B4;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Core.VirtualLive.VirtualLiveAPIManager.ExecuteArchiveCheerPointAPI(/* … */);

    B4:
        return;

    B10:
        UnresolvedCall();
    }

    public void UpdateAvatarMotionProperty(int motionId)
    {
        return;
    }

    public VirtualLiveMatchingStep get_CurrentStep()
    {
        return Result();
    }

    public bool get_IsBeginnerLive()
    {
        return Result();
    }

    public MasterVirtualLive get_MasterVirtualLive()
    {
        return Result();
    }

    public VirtualLiveLogPlatformType get_PlatformType()
    {
        return Result();
    }

    public string get_RoomId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public void set_CurrentStep(VirtualLiveMatchingStep value)
    {
        return;
    }

    private void set_IsBeginnerLive(bool value)
    {
        return;
    }

    private void set_MasterVirtualLive(MasterVirtualLive value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
