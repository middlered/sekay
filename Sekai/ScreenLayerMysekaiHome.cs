// Sekai.ScreenLayerMysekaiHome
namespace Sekai;

class ScreenLayerMysekaiHome
{
    public ScreenLayerMysekaiHome()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public Action GetAction(PlayerActionButtonType actionButtonType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.GetAction);

    B2:
        UnresolvedCall();
    }

    public MysekaiActionButtonBase GetButtonView(PlayerActionButtonType actionButtonType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.GetButtonView);

    B2:
        UnresolvedCall();
    }

    public ValueTuple<PlayerActionButtonType, MysekaiUniqueID> GetCurrentActionButtonType()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.GetCurrentActionButtonType);

    B2:
        UnresolvedCall();
    }

    public void HideUI()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.HideUI);

    B2:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();

    B5:
        ScreenLayerMysekaiHome.SetupMultiPlayConfig(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiHomePresenter>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (w8 == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        Mysekai.HomeSitePerformExecutor.PlayHomeSitePerformAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.Initialize);

    B2:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void RegisterBackKeyProcess()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.RegisterBackKeyProcess);

    B2:
        UnresolvedCall();
    }

    public void RemoveUnusedShowActionButtonStack()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.RemoveUnusedShowActionButtonStack);

    B2:
        UnresolvedCall();
    }

    public void ResetHUDFollowTarget()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.ResetHUDFollowTarget);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickBackButton(Action backButtonAction)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.SetOnClickBackButton);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickEndBirthdayPartyButton(Action action)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.SetOnClickEndBirthdayPartyButton);

    B2:
        UnresolvedCall();
    }

    private void SetupBootData(ScreenLayerMysekaiHomeBootData bootData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void SetupMultiPlayConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Exsits;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if (w8 == 0) goto B16;
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B16:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B17:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomePresenter.Update);

    B2:
        return;
    }

    public void UpdateUI()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.ShowUI);

    B2:
        UnresolvedCall();
    }

    public MysekaiCustomButton get_EditButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.get_EditButton);

    B2:
        UnresolvedCall();
    }

    public MysekaiCustomButton get_MapButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.get_MapButton);

    B2:
        UnresolvedCall();
    }

}
