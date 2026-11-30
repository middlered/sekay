// Sekai.ScreenLayerCollectionGachaSpinAnimation
namespace Sekai;

class ScreenLayerCollectionGachaSpinAnimation
{
    public ScreenLayerCollectionGachaSpinAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public bool IsShowPrivateRoomContent()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        if (x1 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B6:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnClickSkip()
    {
        if (x0 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B12;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToCollectionGachaResaleShopHeader);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeUseVirtualCoinHeader);

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x59
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        if (x0 == 0) goto B10;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);

    B10:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B11:
        UnresolvedCall();
    }

    private void Sekai.ScreenLayerCollectionGachaSpinAnimation.IAnimationCompleted.OnAnimationComplete()
    {
        if (x0 == 0) goto B3;
        VirtualBoothShop.CollectionGachaSpinAnimationView.SetActive(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private void Sekai.ScreenLayerCollectionGachaSpinAnimation.IAnimationStateForward.MoveForward(bool isSkipped)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B16;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (w20 == 0) goto B8;
        if (x0 != 0) goto B12;

    B8:
        return;

    B9:
        if (x0 == 0) goto B16;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B8;

    B12:
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
    }

    private void Sekai.VirtualBoothShop.CollectionGachaSpinAnimationView.IViewHandler.OnClickOk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void Sekai.VirtualBoothShop.CollectionGachaSpinAnimationView.IViewHandler.OnClickRetry()
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B4:
        VirtualShopUtility.CanExecuteBoothShopAction(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        if (x8 == 0) goto B16;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x8 == 0) goto B16;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaBehaviourById(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Utility.UseResourceUtility.ShowDialog);

    B8:
        if (w8 == 0) goto B11;
        if (x19 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x19 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B15:
        TailCall(Sekai.VirtualShopUtility.OpenTimeOverDialog);

    B16:
        UnresolvedCall();
    }

    public void Setup(CollectionGachaService service, CustomProfileCollectionGachaExecuteResponse response, int behaviourId)
    {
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaBehaviourById(/* … */);
        if (x0 == 0) goto B20;
        _ = CustomProfile.MasterCustomProfileCollectionGachaBehavior.CostResourceType;
        if (x26 == 0) goto B33;
        VirtualBoothShop.CollectionGachaSpinAnimationView.Setup(/* … */);
        if (x0 == 0) goto B33;
        VirtualBoothShop.CollectionGachaSpinAnimationView.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x0 == 0) goto B33;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        CallConstructor<VirtualBoothShop.CollectionoGachaAnimation.State.BoxAnimationState>(/* … */);
        if (x23 == 0) goto B33;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B33;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x0 == 0) goto B33;
        _ = System.Threading.CancellationTokenSource.Token;
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        CallConstructor<VirtualBoothShop.CollectionoGachaAnimation.State.ResultShowAnimationState>(/* … */);
        if (x21 == 0) goto B33;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<VirtualBoothShop.CollectionoGachaAnimation.State.AnimationCompletedState>(/* … */);
        if (x20 == 0) goto B33;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B28;

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B22:
        if (w8 == 0) goto B31;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B33:
        UnresolvedCall();
    }

    public void StartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        return;
    }

}
