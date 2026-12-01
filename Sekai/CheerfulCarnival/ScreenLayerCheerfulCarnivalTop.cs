// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalTop
{
    public ScreenLayerCheerfulCarnivalTop()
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

    protected override void Awake()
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
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.EventBootState>(/* … */);
        if (x20 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.EventMainState>(/* … */);
        if (x20 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.EventPlayScenarioState>(/* … */);
        if (x20 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.EventOtherScreenState>(/* … */);
        if (x20 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void BackScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ChangeStateTo(ScreenLayerCheerfulCarnivalTop.StateType to, object[] args)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B8;

    B7:
        return;

    B8:
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    public Texture2D GetTeamTex(int eventId, int teamId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        EventUtility.GetTeamFlagTextureName(/* … */);
        if (x19 == 0) goto B6;

    B3:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        EventUtility.GetTeamFlagTextureLoader(/* … */);
        UnresolvedCall();
        EventUtility.GetTeamFlagTextureName(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 1124 bytes, 64 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.EventUtility.GetMasterEventInSession x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.Service.EventBreakTimeDataService..ctor x1
        // Async call: Sekai.Service.EventBreakTimeDataService.LoadEventBreakTimeData x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        EventUtility.CheckNeedsToRevertMenuBgm(/* … */);
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.OutGameController.PlayBgm);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B10;
        if (x24 == 0) goto B11;

    B7:
        if (x20 == 0) goto B14;

    B8:
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        if (x24 != 0) goto B7;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B14:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.ChangeStateTo(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B16;
        ScreenLayerHeader.set_EnableButton(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.SetupBonusMissionButton(/* … */);
        EventUtility.HasUnreadEpisode(/* … */);
        if (x20 == 0) goto B16;
        TailCall(Sekai.CheerfulCarnival.TopController.SetActiveNewStoryBadge);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void PlayOpeningScenario(EventStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        if (w8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop.ChangeStateTo);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupBonusMissionButton()
    {
        // Generated implementations: 4, 392 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterEventMissionsByEventId(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        UserDataManager.GetMissionStatusMap(/* … */);
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w9, w8
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B30;
        if (x1 != 0) goto B32;
        goto B16;

    B13:
        if (w8 != 0) goto B33;
        goto B20;

    B30:
        UnresolvedCall();
        if (x1 != 0) goto B32;

    B16:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B33;

    B20:
        UnresolvedCall();

    B33:
        if (x1 == 0) goto B22;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B26;
        goto B28;

    B22:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;

    B26:
        CheerfulCarnival.TopController.SetActiveBonusMissionButton(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.CheerfulCarnival.TopController.SetActiveBonusMissionBadge);

    B28:
        UnresolvedCall();
    }

    public void SetupNewStoryBadge()
    {
        EventUtility.HasUnreadEpisode(/* … */);
        if (x19 == 0) goto B2;
        TailCall(Sekai.CheerfulCarnival.TopController.SetActiveNewStoryBadge);

    B2:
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

    public MasterEvent get_EventData()
    {
        return Result();
    }

    public bool get_IgnoreExitProcess()
    {
        return Result();
    }

    public TeamResultController get_TeamResultContent()
    {
        return Result();
    }

    public TopController get_TopContent()
    {
        return Result();
    }

    private void set_EventData(MasterEvent value)
    {
        TailCall(Unresolved);
    }

    public void set_IgnoreExitProcess(bool value)
    {
        return;
    }

}
