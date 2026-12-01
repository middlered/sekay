// Sekai.RankLive.Matching.ScreenLayerRankLiveMatching
namespace Sekai.RankLive.Matching;

class ScreenLayerRankLiveMatching
{
    public ScreenLayerRankLiveMatching()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeStateTo(MatchingRootStateType next)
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

    public MatchingSubState GetCurrentSubStateType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public void GotoLiveGame(int musicDifficultyId, bool isOriginalMember, int vocalId, RankLivePlayerInfoPayload ownInfo, RankLivePlayerInfoPayload opponentInfo)
    {
        // Generated implementations: 1, 16 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B57;
        // cmp w10, #1
        if (ArmCondition.LT) goto B60;
        // cmp x9, #8
        if (ArmCondition.HS) goto B6;
        goto B9;

    B6:

    B7:
        if (ArmCondition.NE) goto B7;
        if (x11 == 0) goto B60;

    B9:

    B10:
        // cmp x9, x10
        if (ArmCondition.NE) goto B10;

    B60:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        MusicUtility.GetMasterMusicAllByMusicDifficultyId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x26 == 0) goto B57;
        if (x19 == 0) goto B57;
        _ = MasterMusicDifficulty.MusicDifficulty;
        System.Enum.ToString(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        MusicCollaborationUtility.GetMusicCollaborationModeState(/* … */);
        UnresolvedCall();
        CallConstructor<RankLiveBootData>(/* … */);
        if (x27 == 0) goto B57;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        LiveModeButton.SaveChanges(/* … */);
        if (x19 == 0) goto B57;
        LiveBootDataBase.SetLiveMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x22 == 0) goto B57;
        if (x0 == 0) goto B57;
        _ = MasterMusic.Categories;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B33;
        goto B34;

    B33:

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B57;
        ScreenManager.AddScreen(/* … */);
        if (x8 == 0) goto B57;
        if (x19 == 0) goto B57;
        if (x8 == 0) goto B57;
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        RankLive.Matching.MatchingView.HideSearchView(/* … */);
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        ScreenLayerRankLiveCellPhone.SetUpLording(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B57;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B84;
        goto B56;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B56;

    B84:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B57;
        ScreenLayerRankLiveLoading.add_OnDownloadError(/* … */);

    B56:
        return;

    B57:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 2420 bytes, 135 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.DeckUtility.GetMainUserDeck x1
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Add x4
        // Async call: Sekai.RankLive.Matching.MatchingView.HideSearchView x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchSeasonImmediatelyBefore x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchSeasonInSession x1
        // Async call: Sekai.RankMatchUtility.TryGetPlayableTimeOf x1
        // Async call: Sekai.RankMatchUtility.TryGetUserRankMatchSeason x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenLayerInsertNoti.get_CurrentNoticeType x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PlayArea x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Action..ctor x2
        // Async call: System.Delegate.Combine x2
        // Async call: System.Object..ctor x6
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Events.UnityAction..ctor x1
        // Async call: UnityEngine.Events.UnityEvent.AddListener x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xfe
        if (ArmCondition.NE) goto B8;
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.TryRemoveCellPhoneScreen);
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.EQ) goto B8;
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);

    B8:
        UnresolvedCall();
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void OnFailedDownload()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void OnFinishedNotice()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 2008 bytes, 143 blocks, 45 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo x1
        // Async call: Sekai.MusicCollaborationUtility.DownloadCollaborationToggleAssetBundleAsync x1
        // Async call: Sekai.RankLive.CommonView.Refresh x2
        // Async call: Sekai.RankLive.CommonView.RefreshForNotJoined x1
        // Async call: Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.ScreenViewData..ctor x2
        // Async call: Sekai.RankMatchUtility.GetEventState x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchGrade x1
        // Async call: Sekai.RankMatchUtility.GetMyMasterRankMatchTier x1
        // Async call: Sekai.RankMatchUtility.GetRankMatchClassesOf x1
        // Async call: Sekai.RankMatchUtility.GetSeasonJoinStatusOf x2
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: Sekai.RankMatchUtility.SafePostPlacementAPIAsync x1
        // Async call: Sekai.RankMatchUtility.TryGetUserRankMatchSeason x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.EnableBlur x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x6
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 3, 2188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnUpdateFriendInviteNotice()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 160 bytes total.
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
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B29;
        OutGameController.PlayBgm(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B25;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B26;
        // cmp x9, x1
        if (ArmCondition.NE) goto B25;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B27;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.SafelyDisconnect);

    B29:
        UnresolvedCall();
    }

    public UniTask PlayNotFixedOpponentNoticeView(NotFixReason notFixReason)
    {
        // Async MoveNext: 1224 bytes, 74 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.RankLive.Matching.ScreenLayerRankLiveMatching.StopNotFixedOpponentNoticeView x1
        // Async call: Sekai.RankMatchUtility.GetCorrespondWordingKey x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SafelyDisconnect(Action onDisconnected)
    {
        // Generated implementations: 1, 92 bytes total.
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
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B39;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B37:
        UnresolvedCall();
        CallConstructor<RankLive.Realtime.DisconnectRequest>(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B32;
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B15;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B11:
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:

    B15:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (x9 != 0) goto B20;
        goto B23;

    B19:
        if (x9 == 0) goto B23;

    B20:

    B21:
        // cmp x11, x22
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        TailJumpIndirect(x4);

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public void StopNotFixedOpponentNoticeView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public bool TryRemoveCellPhoneScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B12;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B11:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B13:
        if (x0 == 0) goto B9;
        ScreenLayerRankLiveCellPhone.ResetToInitPosition(/* … */);
        if (x0 == 0) goto B9;
        ScreenLayerLiveCellPhoneBase.RemoveScreen(/* … */);
        return Result();

    B9:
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

    public UserDeck get_CachedUserDeck()
    {
        return Result();
    }

    public UserInformationModel get_CachedUserInformation()
    {
        return Result();
    }

    public ScreenLayerRankLiveCellPhone get_CellPhone()
    {
        return Result();
    }

    public CommonView get_CommonView()
    {
        return Result();
    }

    public RankMatchUtility.SeasonJoinStatusType get_JoinStatusType()
    {
        return Result();
    }

    public MatchingView get_MatchingView()
    {
        return Result();
    }

    public TopView get_TopView()
    {
        return Result();
    }

    public ScreenLayerRankLiveMatching.ScreenViewData get_ViewData()
    {
        return Result();
    }

    private void set_CachedUserDeck(UserDeck value)
    {
        TailCall(Unresolved);
    }

    private void set_CachedUserInformation(UserInformationModel value)
    {
        TailCall(Unresolved);
    }

    private void set_JoinStatusType(RankMatchUtility.SeasonJoinStatusType value)
    {
        return;
    }

    private void set_ViewData(ScreenLayerRankLiveMatching.ScreenViewData value)
    {
        TailCall(Unresolved);
    }

}
