// Sekai.Multiplay.VirtualLiveLobbyChatWindow
namespace Sekai.Multiplay;

class VirtualLiveLobbyChatWindow
{
    public VirtualLiveLobbyChatWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddLog(string userId, string userName, string message)
    {
        // Generated implementations: 3, 860 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B48;
        UnresolvedCall();
        if (x9 == 0) goto B48;
        if (w9 != 0) goto B6;

    B6:
        UnresolvedCall();
        CallConstructor<LobbyChatLogCell.ViewData>(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        LobbyChatLogCell.Setup(/* … */);
        if (x8 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B48;
        UnresolvedCall();
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x24 == 0) goto B48;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B19:
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x24 == 0) goto B48;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B33;

    B27:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B41;
        if (x21 != 0) goto B45;
        goto B42;

    B32:
        CallIndirect(x8);
        if (w0 != 0) goto B27;

    B33:
        // cmp w8, #2
        if (ArmCondition.NE) goto B35;

    B35:
        if (x0 == 0) goto B48;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B48;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B48;
        LobbyChatLogCell.GetCellHeight(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        CP.MathUtility.ClampMin(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        Multiplay.VirtualLiveLobbyChatWindow.AddLogToWrappedList(/* … */);
        goto B47;

    B41:
        UnresolvedCall();
        if (x21 != 0) goto B45;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B47;

    B47:
        Multiplay.VirtualLiveLobbyChatWindow.UpdateWindowStatusView(/* … */);
        return;

    B48:
        UnresolvedCall();
    }

    private void AddLogToWrappedList(LobbyChatLogCell.ViewData data, int dataIndex)
    {
        // Generated implementations: 2, 808 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.GE) goto B9;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B22;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B22;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        goto B16;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B22;

    B11:
        // cmp w24, w1
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x23 != 0) goto B11;
        goto B22;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B16:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        LobbyChatLogCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x19 == 0) goto B22;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x20 == 0) goto B22;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        return;

    B22:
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
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B8;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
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
        UnityEngine.GameObject.SetActive(/* … */);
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

    public void Initialize(IPlayerManager playerManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B18;

    B6:
        if (x8 == 0) goto B18;

    B7:
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        TailCall(Sekai.Multiplay.VirtualLiveLobbyChatWindow.UpdateWindowStatusView);

    B18:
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
        Multiplay.VirtualLiveLobbyChatWindow.UpdateWrappedLogCells(/* … */);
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
        Multiplay.VirtualLiveLobbyChatWindow.HideChatButtonList(/* … */);
        Multiplay.VirtualLiveLobbyChatWindow.UpdateListTransform(/* … */);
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
        Multiplay.VirtualLiveLobbyChatWindow.HideChatButtonList(/* … */);
        Multiplay.VirtualLiveLobbyChatWindow.UpdateWindowStatusView(/* … */);
        return;
    }

    public void OnClickPlayerDetail(string userId)
    {
        // Generated implementations: 2, 360 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyChatWindow.HideChatButtonList(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        System.Int64.Parse(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    private void OnFriendRequested(FriendUtility.ApprovalStatusType statusType, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.SendToActionPeer);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetEnableReportButton(long otherUserId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (x0 == 0) goto B11;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        if (x0 == 0) goto B11;
        UI.CustomButton.ShowCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    private void SetupButton(string otherUserId, int index)
    {
        // Generated implementations: 5, 2012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.TextUtility.StringToLong(/* … */);
        Multiplay.VirtualLiveLobbyChatWindow.SetEnableReportButton(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B16;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B16:
        UnresolvedCall();
    }

    public void UpdateContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.VirtualLiveLobbyChatWindow.UpdateWrappedLogCells(/* … */);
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
        Multiplay.VirtualLiveLobbyChatWindow.UpdateListTransform(/* … */);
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
        Multiplay.VirtualLiveLobbyChatWindow.UpdateWindowStatusView(/* … */);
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
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #2
        if (ArmCondition.NE) goto B34;
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x20 == 0) goto B51;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B51;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x20 == 0) goto B51;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B34;
        TailCall(Sekai.Multiplay.VirtualLiveLobbyChatWindow.UpdateWrappedChatlogsPosition);

    B34:
        return;

    B35:
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x20 == 0) goto B51;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B51;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        TailCall(UnityEngine.GameObject.SetActive);

    B51:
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
        // Generated implementations: 1, 200 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;

    B6:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (ArmCondition.NE) goto B6;

    B13:
        // cmp w25, w8
        if (ArmCondition.GE) goto B24;
        goto B16;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Multiplay.VirtualLiveLobbyChatWindow.AddLogToWrappedList(/* … */);
        // cmp w9, w8
        if (ArmCondition.GE) goto B24;

    B16:
        if (x8 == 0) goto B25;
        // cmp w8, w21
        if (ArmCondition.LE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        LobbyChatLogCell.Setup(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B25;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (x23 == 0) goto B25;
        LobbyChatLogCell.ChangeBlockStatus(/* … */);
        // cmp w9, w8
        if (ArmCondition.LT) goto B16;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public VirtualLiveLobbyChatWindow.WindowStatus get_Status()
    {
        return Result();
    }

    private void set_Status(VirtualLiveLobbyChatWindow.WindowStatus value)
    {
        return;
    }

}
