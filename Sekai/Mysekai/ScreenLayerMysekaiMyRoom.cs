// Sekai.Mysekai.ScreenLayerMysekaiMyRoom
namespace Sekai.Mysekai;

class ScreenLayerMysekaiMyRoom
{
    public ScreenLayerMysekaiMyRoom()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public Action GetAction(PlayerActionButtonType actionButtonType)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetAction);

    B3:
        UnresolvedCall();
    }

    public MysekaiActionButtonBase GetButtonView(PlayerActionButtonType actionButtonType)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetButtonView);

    B3:
        UnresolvedCall();
    }

    public ValueTuple<PlayerActionButtonType, MysekaiUniqueID> GetCurrentActionButtonType()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.OnShowButtonStack;
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void HideUI()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiCustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B4:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Exsits;
        if (w0 == 0) goto B18;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B15;

    B12:
        UnresolvedCall();
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Exsits;
        if (w0 != 0) goto B5;
        goto B18;

    B14:

    B15:
        CallIndirect(x8);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiMyRoomPresenter>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B19:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomPresenter.Dispose);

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
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomPresenter.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Mysekai.ScreenLayerMysekaiMyRoomPresenter.SetupCollisionAction(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.ForceUpdate);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void RegisterBackKeyProcess()
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomPresenter.RegisterBackKeyProcess);

    B2:
        UnresolvedCall();
    }

    public void RemoveUnusedShowActionButtonStack()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveUnusedShowButtonStack);

    B3:
        UnresolvedCall();
    }

    public void SetOnClickBackButton(Action backButtonAction)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.SetOnClickBackButton);

    B3:
        UnresolvedCall();
    }

    public void SetOnClickEndBirthdayPartyButton(Action action)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiCustomButton.RemoveAllAndAddListener);

    B3:
        UnresolvedCall();
    }

    private void SetupBootData(ScreenLayerMysekaiMyRoomBootData bootData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void Update()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.Update);

    B3:
        UnresolvedCall();
    }

    private UniTask UpdateSiteLevelIfNeeded()
    {
        // Async MoveNext: 1040 bytes, 60 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.RoomSitePerformExecutor.PlayRoomSiteExpansionPerformAsync x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateUI()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomView.ShowUI);

    B2:
        UnresolvedCall();
    }

    public CustomButton get_EditButton()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiMissionHomePanel get_MissionPanel()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

}
