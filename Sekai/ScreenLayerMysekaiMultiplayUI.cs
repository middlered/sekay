// Sekai.ScreenLayerMysekaiMultiplayUI
namespace Sekai;

class ScreenLayerMysekaiMultiplayUI
{
    public ScreenLayerMysekaiMultiplayUI()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void AddLog(UserReportChat chatLog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp x22, x8
        if (ArmCondition.NE) goto B8;
        goto B10;

    B8:
        if (x8 == 0) goto B13;
        // cmp w8, #2

    B10:
        if (x21 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.Multi.MysekaiChatWindow.AddLog);

    B13:
        UnresolvedCall();
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    public void CloseAllSelectorAndShowButtonList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        ScreenLayerMysekaiMultiplayUI.ShowsFooterButton(/* … */);
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private IMysekaiReportCategoryData GetMysekaiReportCategoryData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B17;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.MysekaiMultiplayController.GetMysekaiHousingCompetitionSubmitData(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        return Result();

    B9:
        if (w8 == 0) goto B16;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B17;

    B13:
        UnresolvedCall();
        return Result();

    B16:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 != 0) goto B13;

    B17:
        return Result();

    B14:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B5;
        Mysekai.Multi.MysekaiChatWindow.Hide(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton);

    B5:
        UnresolvedCall();
    }

    private void HideOwnerProfileButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickChat()
    {
        if (x0 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        _ = Mysekai.Multi.MysekaiChatWindow.HasLog;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B8;
        Mysekai.Multi.MysekaiChatWindow.Show(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.InputField.ActivateInputField);

    B8:
        UnresolvedCall();
    }

    private void OnClickMotion()
    {
        // Generated implementations: 1, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public void OnClickPlayerDetail()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B29;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;

    B6:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B31;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B31:
        UnresolvedCall();
        goto B32;

    B12:

    B32:
        CallIndirect(x9);
        System.Int64.Parse(/* … */);
        ScreenLayerMysekaiMultiplayUI.GetMysekaiReportCategoryData(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (w8 == 0) goto B24;
        if (x19 != 0) goto B28;
        goto B25;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B23:
        return;

    B24:
        UnresolvedCall();
        if (x19 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    private void OnClickStamp()
    {
        // Generated implementations: 1, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void OnCloseSelector()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B13:
        UnresolvedCall();
        ScreenLayerMysekaiMultiplayUI.ShowsFooterButton(/* … */);
        if (w0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnFriendRequested(FriendUtility.ApprovalStatusType statusType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B24;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B10;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 == 0) goto B20;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B22;

    B18:
        return;

    B25:
        CallIndirect(x9);
        if (x19 != 0) goto B13;

    B20:
        UnresolvedCall();

    B21:

    B22:
        TailJumpIndirect(x5);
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.MysekaiMultiplayController.SetupMultiUI(/* … */);
        ScreenLayerMysekaiMultiplayUI.SetupAvatarMotionSelector(/* … */);
        ScreenLayerMysekaiMultiplayUI.SetupStampSelector(/* … */);
        ScreenLayerMysekaiMultiplayUI.SetupButtonCallBacks(/* … */);
        ScreenLayerMysekaiMultiplayUI.ShowsProfileButton(/* … */);
        if (w0 == 0) goto B5;
        ScreenLayerMysekaiMultiplayUI.ShowOwnerProfileButton(/* … */);
        goto B6;

    B5:
        ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton(/* … */);

    B6:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.Multi.MysekaiChatWindow.Initialize(/* … */);
        ScreenLayerMysekaiMultiplayUI.Hide(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B12:
        UnresolvedCall();
    }

    private void OnScreenShotOnlyMode(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B15:
        UnresolvedCall();
    }

    public void OnSubmitTalk(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        System.String.Trim(/* … */);
        if (x0 == 0) goto B12;
        System.String.Replace(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B8;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        goto B10;

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.UI.InputField.set_text);

    B12:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        Mysekai.EventDispatcher.Remove(/* … */);
        TailCall(Sekai.ScreenLayer.OnWillExit);

    B4:
        UnresolvedCall();
    }

    private void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    public void SetupAvatarMotionSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SetupButtonCallBacks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    private void SetupStampSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        ScreenLayerMysekaiMultiplayUI.ShowsFooterButton(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        Mysekai.Multi.MysekaiChatWindow.Show(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);

    B6:
        ScreenLayerMysekaiMultiplayUI.ShowsProfileButton(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.ShowOwnerProfileButton);

    B8:
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton);

    B9:
        UnresolvedCall();
    }

    private void ShowOwnerProfileButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B5:
        UnresolvedCall();
    }

    private bool ShowsFooterButton()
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
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LT) goto B28;
        goto B16;

    B15:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LT) goto B28;

    B16:
        _ = Mysekai.Site.SiteManager.IsExistInstance;
        if (w0 == 0) goto B19;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B31;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B28;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsCapturing(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B30;

    B28:
        return Result();

    B29:

    B30:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #0
        return Result();

    B31:
        UnresolvedCall();
    }

    private bool ShowsProfileButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B3:
        goto B17;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GT) goto B28;
        goto B19;

    B17:
        return Result();

    B18:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GT) goto B28;

    B19:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.MysekaiMultiplayController.IsExhibitionMode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B30;

    B28:
        return Result();

    B29:

    B30:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #0
        return Result();

    B31:
        UnresolvedCall();
    }

    public void ToggleOwnerProfileButtonVisibility(bool showsOwnerProfileButton)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.ShowOwnerProfileButton);

    B2:
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B7:
        ScreenLayerMysekaiMultiplayUI.ShowsFooterButton(/* … */);
        if (w0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        ScreenLayerMysekaiMultiplayUI.Show(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiMultiplayUI.HideOwnerProfileButton);

    B10:
        if (w8 == 0) goto B5;
        ScreenLayerMysekaiMultiplayUI.Hide(/* … */);

    B5:
        return;
    }

    private bool ValidateMessage(string message)
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public MysekaiChatWindow get_ChatWindow()
    {
        return Result();
    }

    public Action<int> get_OnEmoteAction()
    {
        return Result();
    }

    public Action<string> get_OnSpeak()
    {
        return Result();
    }

    public Action<int> get_OnStampAction()
    {
        return Result();
    }

    public void set_OnEmoteAction(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnSpeak(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStampAction(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
