// Sekai.ScreenLayerLiveBoostPresent
namespace Sekai;

class ScreenLayerLiveBoostPresent
{
    public ScreenLayerLiveBoostPresent()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeStateParam(bool isOpen)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B5;
        // cmp w20, #0
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void Close()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.ScreenLayerLiveBoostPresent.CloseCore);
    }

    private void CloseCore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void CloseDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void CreateLiveBoostList()
    {
        // Generated implementations: 1, 24 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterBoostPresentsAll(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B96;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B96;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B97;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B97:
        UnresolvedCall();
        goto B98;

    B16:

    B98:
        CallIndirect(x9);

    B18:
        if (x20 == 0) goto B49;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<LiveBoostPresentCell.ViewData>(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B51;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterBoostPresentCost(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        UserDataManager.GetUserBoostGranteds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        goto B18;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B58;

    B48:
        return;

    B49:
        UnresolvedCall();
        goto B94;

    B50:
        UnresolvedCall();
        goto B94;

    B51:
        UnresolvedCall();
        goto B94;

    B52:
        UnresolvedCall();
        goto B94;

    B53:
        UnresolvedCall();
        goto B94;

    B54:
        UnresolvedCall();
        goto B94;

    B55:
        UnresolvedCall();
        goto B94;

    B56:
        UnresolvedCall();
        goto B94;

    B57:
        UnresolvedCall();
        goto B94;

    B58:
        UnresolvedCall();
        goto B94;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        goto B88;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w19, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B87:
        UnresolvedCall();

    B88:
        // cmp w19, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnityEngine.Debug.LogError(/* … */);
        goto B48;

    B93:
        UnresolvedCall();
        UnresolvedCall();

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B7;
        return;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.ScreenLayerLiveBoostPresent.CloseCore);

    B9:
        TailCall(Sekai.ScreenLayerLiveBoostPresent.Open);
    }

    public void OnClickLiveBoostPresent(LiveBoostPresentCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.ScreenLayerLiveBoostPresent.CloseCore);

    B5:
        UnresolvedCall();
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void OnCompleteCloseTween()
    {
        TailCall(Sekai.ScreenLayerLiveBoostPresent.ChangeStateParam);
    }

    private void OnCompleteOpenTween()
    {
        TailCall(Sekai.ScreenLayerLiveBoostPresent.ChangeStateParam);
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
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B22;
        UnityEngine.Transform.set_position(/* … */);
        ScreenLayerLiveBoostPresent.ChangeStateParam(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.NE) goto B19;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B21;

    B19:
        UnresolvedCall();

    B20:

    B21:
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        LiveBoostPresentCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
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

    B11:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Open()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CP.SystemUtility.SafeCallback(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        ScreenLayerLiveBoostPresent.CreateLiveBoostList(/* … */);
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.SystemUtility.SafeCallback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        ScreenLayerLiveBoostPresent.CreateLiveBoostList(/* … */);
        if (x8 == 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void RefreshList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerLiveBoostPresent.CreateLiveBoostList(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    public void UpdateVisibleButton(MatchingScreenReady.LiveBonusPresentViewMode viewMode)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        // cmp w19, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public Action get_OnCloseStartEvent()
    {
        return Result();
    }

    public Action get_OnOpenStartEvent()
    {
        return Result();
    }

    public Action<MasterBoostPresent> get_OnSelectedCellEvent()
    {
        return Result();
    }

    public void set_OnCloseStartEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnOpenStartEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSelectedCellEvent(Action<MasterBoostPresent> value)
    {
        TailCall(Unresolved);
    }

}
