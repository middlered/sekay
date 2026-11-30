// Sekai.Mysekai.Multi.MysekaiChatWindow
namespace Sekai.Mysekai.Multi;

class MysekaiChatWindow
{
    public MysekaiChatWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRoomKickoutService>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddLog(UserReportChat chatLog)
    {
        // Generated implementations: 2, 96 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiChatWindow.<>c__DisplayClass43_0>(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        if (x23 == 0) goto B39;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<LobbyChatLogCell.ViewData>(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        LobbyChatLogCell.Setup(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B39;
        UnresolvedCall();
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x24 == 0) goto B39;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        Mysekai.MysekaiMultiplayPlayerController.IsMutedUserId(/* … */);
        if (w8 == 0) goto B26;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B26:
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B39;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B39;
        LobbyChatLogCell.GetCellHeight(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        CP.MathUtility.ClampMin(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        Mysekai.Multi.MysekaiChatWindow.AddLogToWrappedList(/* … */);
        goto B38;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B38;

    B38:
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        return;

    B39:
        UnresolvedCall();
    }

    private void AddLogToWrappedList(LobbyChatLogCell.ViewData data, int dataIndex)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        CallConstructor<Mysekai.Multi.MysekaiChatWindow.<>c__DisplayClass45_0>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.GE) goto B10;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        System.Int32.ToString(/* … */);
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        goto B17;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B23;

    B12:
        // cmp w24, w1
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x23 != 0) goto B12;
        goto B23;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B17:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        LobbyChatLogCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B23;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x20 == 0) goto B23;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B9;
        // cmp x9, x8
        // cmp x9, x8
        goto B10;

    B9:

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void Hide()
    {
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B2:
        UnresolvedCall();
    }

    public void HideChatButtonList()
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        Mysekai.ChatButtonList.Hide(/* … */);
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        if (x20 != 0) goto B11;
        goto B19;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 == 0) goto B15;
        if (x20 == 0) goto B16;

    B13:
        if (x19 == 0) goto B19;

    B14:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B14;

    B19:
        UnresolvedCall();
    }

    public void Initialize()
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

    B2:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B13;

    B6:
        if (x8 == 0) goto B13;

    B7:
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B13:
        UnresolvedCall();
    }

    public void OnBeginDrag(PointerEventData eventData)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetUICamera(/* … */);
        if (x20 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return;

    B11:
        UnresolvedCall();
    }

    private void OnChangePlayerMute(string userId, bool isMute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiChatWindow.UpdateWrappedLogCells(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        Mysekai.Multi.MysekaiChatWindow.HideChatButtonList(/* … */);
        Mysekai.Multi.MysekaiChatWindow.UpdateListTransform(/* … */);
        return;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickOpen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        Mysekai.Multi.MysekaiChatWindow.HideChatButtonList(/* … */);
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        return;
    }

    public void OnClickPlayerDetail(string userId)
    {
        // Generated implementations: 2, 244 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiChatWindow.<>c__DisplayClass54_0>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.Multi.MysekaiChatWindow.HideChatButtonList(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        System.Int64.Parse(/* … */);
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        goto B7;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetUICamera(/* … */);
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        Mysekai.Multi.MysekaiChatWindow.SetPosition(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ChatButtonList.SetButtonListX);

    B2:
        UnresolvedCall();
    }

    private void OnFriendRequested(FriendUtility.ApprovalStatusType statusType, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B12;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B14;

    B12:
        return;

    B13:

    B14:
        TailJumpIndirect(x5);

    B15:
        UnresolvedCall();
    }

    private void OnHide()
    {
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetCellClickEvent(string id, int index, LobbyChatLogCell cell)
    {
        // Generated implementations: 2, 384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiChatWindow.<>c__DisplayClass44_0>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = LobbyChatLogCell.ButtonRootPosition;
        Mysekai.Multi.MysekaiChatWindow.SetupButtonList(/* … */);
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B12;
        Mysekai.ChatButtonList.Show(/* … */);
        goto B9;

    B8:
        Mysekai.Multi.MysekaiChatWindow.HideChatButtonList(/* … */);

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B12;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B12:
        UnresolvedCall();
    }

    private void SetClickEnable(bool state)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private void SetPosition(Vector2 newPosition)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B6;
        // fcmp s9, #0.0
        // fcmp s9, s0
        // fcmp s8, s0
        // fcmp s8, #0.0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    private void SetupButtonList(string otherUserId, int index, Vector3 buttonRootPosition)
    {
        // Generated implementations: 3, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiChatWindow.<>c__DisplayClass38_0>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.ChatButtonList.SetupButton);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w8, #0
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    private void ShowReportDialog(int index, string otherUserId)
    {
        // Generated implementations: 2, 912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiChatWindow.<>c__DisplayClass56_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.ShowCommunityReportDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void UpdateContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiChatWindow.UpdateWrappedLogCells(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;

    B4:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B10;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x21 == 0) goto B10;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w20, w0
        if (ArmCondition.LT) goto B4;

    B9:
        Mysekai.Multi.MysekaiChatWindow.UpdateListTransform(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateListTransform()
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
        if (x0 == 0) goto B46;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x0 == 0) goto B46;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B11:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        LobbyChatLogCell.GetCellHeight(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B44;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B13;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B36;
        if (x20 == 0) goto B37;

    B33:
        // cmp x9, x8
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B34:
        CP.MathUtility.ClampMin(/* … */);
        if (x0 == 0) goto B46;
        goto B40;

    B36:
        UnresolvedCall();
        if (x20 != 0) goto B33;

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B38:
        if (x0 == 0) goto B46;

    B40:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        Mysekai.Multi.MysekaiChatWindow.UpdateWindowStatusView(/* … */);
        return;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateWindowStatusView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (w8 == 0) goto B19;

    B4:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        Mysekai.ChatButtonList.Hide(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiChatWindow.SetClickEnable);

    B18:
        if (w8 != 0) goto B4;

    B19:
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x20 == 0) goto B59;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B59;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B59;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x20 == 0) goto B59;
        UnityEngine.Transform.set_localScale(/* … */);
        Mysekai.Multi.MysekaiChatWindow.SetClickEnable(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B40;
        TailCall(Sekai.Mysekai.Multi.MysekaiChatWindow.UpdateWrappedChatlogsPosition);

    B40:
        return;

    B41:
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x20 == 0) goto B59;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B59;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B59;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B59;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.Multi.MysekaiChatWindow.SetClickEnable(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(Sekai.Mysekai.Multi.MysekaiChatWindow.SetPosition);

    B59:
        UnresolvedCall();
    }

    private void UpdateWrappedChatlogsPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B32;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        LobbyChatLogCell.GetCellHeight(/* … */);
        if (x0 != 0) goto B4;
        goto B32;

    B8:
        if (x0 == 0) goto B32;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3
        if (ArmCondition.PL) goto B20;
        if (x0 == 0) goto B32;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B32;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        LobbyChatLogCell.GetCellHeight(/* … */);
        if (x0 != 0) goto B12;
        goto B32;

    B20:
        if (x0 == 0) goto B32;
        // cmp w20, #1
        if (ArmCondition.MI) goto B31;

    B23:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        LobbyChatLogCell.GetCellHeight(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B32;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B32;
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w20, #0
        if (ArmCondition.GT) goto B23;

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private void UpdateWrappedLogCells()
    {
        // Generated implementations: 1, 112 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.LT) goto B19;

    B12:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (ArmCondition.NE) goto B12;

    B19:
        // cmp w25, w8
        if (ArmCondition.GE) goto B30;
        goto B22;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.Multi.MysekaiChatWindow.AddLogToWrappedList(/* … */);
        // cmp w9, w8
        if (ArmCondition.GE) goto B30;

    B22:
        if (x8 == 0) goto B31;
        // cmp w8, w21
        if (ArmCondition.LE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        LobbyChatLogCell.Setup(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B31;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x23 == 0) goto B31;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        // cmp w9, w8
        if (ArmCondition.LT) goto B22;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    public bool get_HasLog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public MysekaiChatWindow.WindowStatus get_Status()
    {
        return Result();
    }

    private void set_Status(MysekaiChatWindow.WindowStatus value)
    {
        return;
    }

}
