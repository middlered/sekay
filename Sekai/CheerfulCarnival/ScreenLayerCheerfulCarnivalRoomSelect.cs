// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalRoomSelect
{
    public ScreenLayerCheerfulCarnivalRoomSelect()
    {
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase..ctor);
    }

    protected override void ChangeContent(ScreenLayerMultiRoomSelectBase.ContentType type, bool isAnim = true)
    {
        // Generated implementations: 4, 568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.<>c__DisplayClass44_0>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (w1 == 0) goto B14;

    B7:
        // cmp w1, #2
        if (ArmCondition.NE) goto B12;
        ScreenLayerMultiRoomSelectBase.SetContentPanelActive(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B26;
        goto B29;

    B12:
        if ((w21 & (1UL << 0)) == 0) goto B22;
        // cmp w1, #0
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.PlayStateAnimation);

    B14:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (w1 != 0) goto B7;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B28;
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.SetContentPanelActive);

    B22:
        ScreenLayerMultiRoomSelectBase.SetContentPanelActive(/* … */);
        if (w8 == 0) goto B27;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;

    B26:
        TailCall(Unresolved);

    B27:
        return;

    B28:
        goto B7;

    B29:
        UnresolvedCall();
    }

    private void CreatePrivateRoom(MasterMultiLiveLobby lobby, LiveRuleType ruleType = (LiveRuleType)0)
    {
        // Generated implementations: 3, 1148 bytes total.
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
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        EventUtility.IsPlayableEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B7:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.TransitionHome);

    B8:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.CreatePrivateRoom);

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    private void EnterPrivateRoom()
    {
        // Generated implementations: 3, 1148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        EventUtility.IsPlayableEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B7:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.TransitionHome);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.EnterPrivateRoom);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 2080 bytes, 117 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x1
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x3
        // Async call: Sekai.CheerfulCarnival.PartyMatchingOrganizer..ctor x1
        // Async call: Sekai.EventUtility.GetMasterEventInSession x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x2
        // Async call: Sekai.ScreenManager.RemoveScreen x2
        // Async call: Sekai.ScreenManager.ShowBackgroundSync x1
        // Async call: Sekai.ScreenManager.get_Instance x7
        // Async call: Sekai.StorySelectableEventStory..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnClickFreeMatch()
    {
        // Generated implementations: 3, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.<>c__DisplayClass45_0>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerMultiRoomSelectBase.ShowMatchingDialog(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B11:
        if (w8 == 0) goto B32;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.WriteLog(/* … */);
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B38;
        CheerfulCarnival.PartyMatchingOrganizer.StartPublicPartyMatching(/* … */);

    B20:
        return;

    B21:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.TransitionHome);

    B22:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B24:
        if (w8 == 0) goto B36;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogError);

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B38:
        UnresolvedCall();
    }

    public void OnClickFreeMatchCreate()
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.CreatePrivateRoom);
    }

    public void OnClickVeteranMatch()
    {
        // Generated implementations: 3, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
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

    B44:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.<>c__DisplayClass47_0>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        Multiplay.MultiLiveUtility.IsPenalty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerMultiRoomSelectBase.ShowMatchingDialog(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B11:
        if (w8 == 0) goto B32;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.WriteLog(/* … */);
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B38;
        CheerfulCarnival.PartyMatchingOrganizer.StartPublicPartyMatching(/* … */);

    B20:
        return;

    B21:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.TransitionHome);

    B22:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B24:
        if (w8 == 0) goto B36;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogError);

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B38:
        UnresolvedCall();
    }

    public void OnClickVeteranMatchCreate()
    {
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.CreatePrivateRoom);
    }

    protected override void OnExitScene()
    {
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.OnExitScene);
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerMultiRoomSelectBase.OnExitStart(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B35;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMultiRoomSelectBase.OnExitStart(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x79
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B35;
        MultiLive.Base.BaseMatchingOrganizer<object, object>.Destroy(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x79
        if (ArmCondition.EQ) goto B33;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xc
        if (ArmCondition.EQ) goto B33;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B33;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B29;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.RemoveScreen(/* … */);

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.HideBackground(/* … */);

    B33:
        if (x0 == 0) goto B35;
        TailCall(Sekai.CheerfulCarnival.TeamAnnounce.Dispose);

    B35:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.OnExited);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 3, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B53;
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
        UnresolvedCall();

    B53:
        ScreenLayerMultiRoomSelectBase.OnInitComponent(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B49;
        UnityEngine.Animator.Play(/* … */);

    B5:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.RefreshEventView(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterMultiLiveLobbyMap(/* … */);
        if (w8 == 0) goto B55;
        if (x1 != 0) goto B58;
        goto B56;

    B55:
        UnresolvedCall();
        if (x1 != 0) goto B58;

    B56:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x1 != 0) goto B63;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B25;

    B22:
        UnresolvedCall();

    B23:
        _ = MasterMultiLiveLobby.MatchingLogicType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B30;

    B24:
        // cmp w23, w8
        if (ArmCondition.GE) goto B46;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        _ = MasterMultiLiveLobby.MatchingLogicType;
        if (w8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        goto B22;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        DeckUtility.GetMainDeckTotalPower(/* … */);
        if (x0 == 0) goto B49;
        // cmp w22, w24
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w22, w24
        if (ArmCondition.GE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B49;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B37:
        if (w8 == 0) goto B50;
        UnresolvedCall();
        if (x23 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B40:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B43:
        // cmp w8, #2
        if (ArmCondition.LS) goto B50;
        UnresolvedCall();
        if (x20 == 0) goto B49;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B46:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B49;
        CheerfulCarnival.TeamAnnounce.Setup(/* … */);
        if (x0 == 0) goto B49;
        CheerfulCarnival.TeamAnnounce.InitComponent(/* … */);
        MusicCollaborationUtility.DownloadCollaborationToggleAssetBundleAsync(/* … */);
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnJoinRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenLayerMultiRoomSelectBase.OnJoinRoom(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B9:
        UnresolvedCall();
        ScreenLayerMultiRoomSelectBase.OnJoinRoom(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnMatchingFailed(ErrorReason errorReason)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMultiRoomSelectBase.CloseMatchingDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.OnScreenStart);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayerMultiRoomSelectBase.OnWillExit);
    }

    protected override void PlayExitAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.PlayStateAnimation);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.ScreenLayer.ExitAnimationDone);
    }

    protected override void PlayStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x79
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #0x78
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #4
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B15;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B15:
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.PlayStateAnimation);

    B10:
        if (x0 == 0) goto B16;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Animator.Update(/* … */);

    B13:
        TailCall(Sekai.ScreenLayer.StartAnimationDone);

    B16:
        UnresolvedCall();
    }

    private void PlayStateAnimation(string stateName, Action callback)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect.<>c__DisplayClass41_0>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        UnityEngine.Animator.StringToHash(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Animator.HasState(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B21;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Animator.Update(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        return;

    B9:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private void RefreshEventView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B37;
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x8 == 0) goto B37;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B37;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 != 0) goto B6;
        goto B37;

    B10:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        CallIndirect(x9);

    B13:
        EventUtility.TryGetCheerfulCarnivalOpponentTeamsInSession(/* … */);
        if (w0 == 0) goto B28;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x8 == 0) goto B37;

    B20:
        // cmp w22, w9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B37;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 != 0) goto B20;

    B37:
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (x20 == 0) goto B37;
        CallIndirect(x9);

    B28:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B33;
        EventUtility.TryGetCheerfulCarnivalSummaryFrom(/* … */);
        if (w0 == 0) goto B36;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        goto B39;

    B33:
        if (x0 == 0) goto B37;

    B39:
        CallIndirect(x9);

    B36:
        return;
    }

    public void SetPhoneOpenAnimation()
    {
        return;
    }

    private void TransitionHome()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B10;

    B9:
        if (x20 == 0) goto B11;

    B3:
        TailCall(Sekai.EventUtility.ShowNotPlayableEventDialog);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B11:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.EventUtility.ShowNotPlayableEventDialog);
    }

    protected override RoomIdJoinContent.Type get_IdJoinContentType()
    {
        return Result();
    }

    protected override MultiliveLobbyType get_LobbyType()
    {
        return Result();
    }

    protected override IPrivateMatchOrganizer get_PrivateMatchOrganizerCreator()
    {
        return Result();
    }

}
