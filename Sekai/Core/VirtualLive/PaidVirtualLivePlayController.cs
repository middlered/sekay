// Sekai.Core.VirtualLive.PaidVirtualLivePlayController
namespace Sekai.Core.VirtualLive;

class PaidVirtualLivePlayController
{
    public PaidVirtualLivePlayController()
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
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x9 == 0) goto B10;
        // cmp w9, #6
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecutePaidCheerMessageAPI);

    B7:
        if (x5 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void ExecuteCheerPointAPI(bool isForce = false)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w9, #6
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B8;
        Core.VirtualLive.VirtualLiveAPIManager.ExecutePaidCheerPointAPI(/* … */);

    B7:
        return;

    B8:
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
        TailCall(Sekai.Core.VirtualLive.VirtualLiveAPIManager.ExecutePaidFinishAPI);

    B11:
        UnresolvedCall();
    }

    public void FinishVirtualLive()
    {
        TailCall(Sekai.Core.VirtualLive.PaidVirtualLivePlayController.FinishVirtualLive);
    }

    public void LeaveLive(Action onFinished)
    {
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #6
        if (ArmCondition.NE) goto B6;

    B5:
        TailCall(Sekai.Core.VirtualLive.PaidVirtualLivePlayController.FinishVirtualLive);

    B6:
        if (x1 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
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
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterPaidVirtualLives(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        UserDataManager.GetUserPaidVirtualLiveStatus(/* … */);
        if (x0 == 0) goto B13;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B7:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B10:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B16;
        Core.VirtualLive.VirtualLiveAPIManager.ExecutePaidStartAPI(/* … */);
        return;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B18;

    B15:
        return;

    B16:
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
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (x9 == 0) goto B13;
        // cmp w9, #6
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B13;
        Core.VirtualLive.VirtualLiveAPIManager.ExecutePaidCheerPointAPI(/* … */);

    B4:
        return;

    B13:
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
