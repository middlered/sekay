// Sekai.Mysekai.ScreenLayerMysekaiMyRoomPresenter
namespace Sekai.Mysekai;

class ScreenLayerMysekaiMyRoomPresenter
{
    public ScreenLayerMysekaiMyRoomPresenter(ScreenLayerMysekaiMyRoomView screenView, ScreenLayerMysekaiMyRoomBootData bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiMyRoomModel>(/* … */);
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiMyRoomPresenter.SetupView(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiMyRoomPresenter.SetupPresenter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomPresenter.RegisterBackKeyProcess);

    B9:
        UnresolvedCall();
    }

    private void ChangeSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        _ = ScreenManager.OnExecuteMysekaiBackKeyProcess;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B17;
        // cmp x9, x1
        if (ArmCondition.NE) goto B11;

    B17:
        ScreenManager.set_OnExecuteMysekaiBackKeyProcess(/* … */);

    B14:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public Action GetAction(PlayerActionButtonType actionButtonType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetAction);

    B5:
        UnresolvedCall();
    }

    public MysekaiActionButtonBase GetButtonView(PlayerActionButtonType actionButtonType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetButtonView);

    B5:
        UnresolvedCall();
    }

    public ValueTuple<PlayerActionButtonType, MysekaiUniqueID> GetCurrentActionButtonType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.OnShowButtonStack;
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.ScreenLayerMysekaiMyRoomPresenter.SetupCollisionAction(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.ForceUpdate);

    B4:
        UnresolvedCall();
    }

    private void OnChangeReviewStatus()
    {
        if (x8 == 0) goto B4;
        Mysekai.ScreenLayerMysekaiMyRoomModel.ChangeReviewStatus(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.ReviewStatusChanged);

    B4:
        UnresolvedCall();
    }

    private void OnClickEditMode()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnEnterCollisionObject(ICollisionObject collisionObject)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.AddShowButtonStack);

    B5:
        UnresolvedCall();
    }

    private void OnExitCollisionObject(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        Mysekai.MysekaiTutorialUtility.NavigationIconReset(/* … */);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.GameStateManager.HasContext(/* … */);
        if (w0 == 0) goto B9;
        Mysekai.MysekaiTutorialUtility.NavigationIconReset(/* … */);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveShowButtonStack);

    B11:
        UnresolvedCall();
    }

    private void OnShowEntryDetail()
    {
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionEntryDetailDialog.Show);

    B7:
        return;

    B8:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionEntryDetailDialog.Show);

    B9:
        UnresolvedCall();
    }

    public void RegisterBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B12:
        _ = ScreenManager.OnExecuteMysekaiBackKeyProcess;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;

    B13:
        TailCall(Sekai.ScreenManager.set_OnExecuteMysekaiBackKeyProcess);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;

    B9:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void RemoveUnusedShowActionButtonStack()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveUnusedShowButtonStack);

    B5:
        UnresolvedCall();
    }

    private void SetupCallback(ScreenLayerMysekaiMyRoomBootData bootData)
    {
        if (x1 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetupCollisionAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetupCollisionEvent);

    B5:
        UnresolvedCall();
    }

    private void SetupModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiMyRoomModel>(/* … */);
        TailCall(Unresolved);
    }

    private void SetupPresenter(ScreenLayerMysekaiMyRoomView screenView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButton.MysekaiActionButtonsPresenter>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.Setup);

    B7:
        UnresolvedCall();
    }

    private void SetupView(ScreenLayerMysekaiMyRoomView screenView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomView.Setup);

    B4:
        UnresolvedCall();
    }

    public void Update()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.Update);

    B5:
        UnresolvedCall();
    }

}
