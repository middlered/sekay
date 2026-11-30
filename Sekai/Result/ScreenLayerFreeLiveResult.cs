// Sekai.Result.ScreenLayerFreeLiveResult
namespace Sekai.Result;

class ScreenLayerFreeLiveResult
{
    public ScreenLayerFreeLiveResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveResultBase..ctor);
    }

    public void ChangeStateTo(ScreenLayerFreeLiveResult.ResultState state)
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

    public override bool IsPlayingResultVoice()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private UniTaskVoid OnAllStateEnd()
    {
        // Async MoveNext: 1120 bytes, 63 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AutoLiveUtility.CheckAndNextLive x1
        // Async call: Sekai.AutoLiveUtility.IsRunningConsecutiveAutoLive x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveResultBase.OnBoot(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B75;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B75;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicUtility.GetUserMusicResult(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        MusicUtility.GetUserMusicResult(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        PreliminaryTournamentUtility.GetPreliminaryTournamentResult(/* … */);
        if (x0 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B44;
        goto B75;

    B40:
        if (x20 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B44;
        goto B75;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;

    B44:
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #1
        if (ArmCondition.NE) goto B58;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<UserPreliminaryTournamentLiveClearRequest>(/* … */);
        if (x21 == 0) goto B75;
        if (x20 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<PutPreliminaryTournamentLiveClearAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B75;
        goto B74;

    B58:
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<UserLiveClearRequest>(/* … */);
        if (x21 == 0) goto B75;
        if (x20 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<UserLiveCharacterArchiveVoiceModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        ResultUtility.GetUnreadPlayedCutInVoiceGroupIds(/* … */);
        if (x0 == 0) goto B75;
        // cmp w8, #0
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<PutUserLiveClearAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B75;

    B74:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B75:
        UnresolvedCall();
    }

    public void OnClickMusicSelectButton()
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PlayArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.HideBackgroundDisableBlur(/* … */);
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B14;
        if (x20 == 0) goto B15;

    B12:
        if (x19 == 0) goto B18;

    B13:
        TailCall(Sekai.ScreenManager.ShowBackground);

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

    private void OnClickToEventTopButton()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B12;

    B9:
        if (x19 == 0) goto B15;

    B10:
        TailCall(Sekai.ScreenManager.ShowBackground);

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    public void OnEventResultEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    protected override void OnExitScene()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnExitScene);
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnExitStart);
    }

    protected override void OnExited()
    {
        ScreenLayerLiveResultBase.OnExited(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B3:
        UnresolvedCall();
    }

    private void OnFinishLiveClearAPI(APICore<UserLiveClearRequest, UserLiveClearResponse> param)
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
        if (x20 == 0) goto B134;
        if (x8 == 0) goto B134;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        ScreenLayerLiveResultBase.SetHasActiveEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        // cmp w23, #0
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        ResultUtility.CalcScoreRank(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x0 == 0) goto B134;
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x27 == 0) goto B134;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x25 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B134;
        Result.SoloLiveMusicInfo.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ResultUtility.CheckLiveClear(/* … */);
        // cmp w21, #0
        UnresolvedCall();
        if (x0 == 0) goto B134;
        Result.SoloLiveScoreSummary.SetData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B134;
        Result.SoloLiveScoreResult.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (w8 == 0) goto B55;
        if (x22 == 0) goto B134;
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;
        goto B60;

    B55:
        if (x22 == 0) goto B134;
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;

    B60:
        UnityEngine.GameObject.SetActive(/* … */);
        Result.ScreenLayerFreeLiveResult.SetupFastRateFlick(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<Result.LiveReward.Data>(/* … */);
        if (x0 == 0) goto B134;
        Result.LiveReward.SetData(/* … */);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        DeckUtility.GetMainDeck(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<Result.ExpReward.Data>(/* … */);
        if (x0 == 0) goto B134;
        Result.ExpReward.SetData(/* … */);
        if (x0 == 0) goto B87;
        MasterEvent.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        if (w8 == 0) goto B77;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        goto B78;

    B77:

    B78:
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B81;
        if (x22 == 0) goto B134;
        goto B83;

    B81:
        if (x22 == 0) goto B134;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<Result.EventResult.Data>(/* … */);
        if (x0 == 0) goto B134;
        Result.EventResult.SetData(/* … */);

    B87:
        Result.ScreenLayerFreeLiveResult.SetupResultCharacter3D(/* … */);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (w8 == 0) goto B100;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B101;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.GetEventState(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B101;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        goto B101;

    B100:

    B101:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B134;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        AdjustManager.TrackEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x21 == 0) goto B132;
        if (w8 == 0) goto B132;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        // cmp w25, #0
        InheritLimitData.Add(/* … */);

    B132:
        ScreenLayerLiveResultBase.CheckFinishedScreenBootDone(/* … */);

    B133:
        return;

    B134:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        TailCall(Sekai.ScreenLayerLiveResultBase.OnFinishStartAnimation);
    }

    private void OnFinishTournamentLiveClearAPI(APICore<UserPreliminaryTournamentLiveClearRequest, UserPreliminaryTournamentLiveClearResponse> param)
    {
        // Generated implementations: 2, 340 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B93;
        if (x8 == 0) goto B93;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B92;
        UnresolvedCall();
        CallConstructor<UserLiveClearResponse>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        ResultUtility.CalcScoreRank(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        AdjustManager.TrackEvent(/* … */);
        CallIndirect(x9);
        LiveSettingData.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B93;
        if (w8 == 0) goto B63;
        if (x25 != 0) goto B67;
        goto B64;

    B63:
        UnresolvedCall();
        if (x25 != 0) goto B67;

    B64:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetTechnicalScore(/* … */);
        if (x0 == 0) goto B93;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x24 == 0) goto B93;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B93;
        Result.SoloLiveMusicInfo.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ResultUtility.CheckLiveClear(/* … */);
        // cmp w24, #0
        UnresolvedCall();
        if (x0 == 0) goto B93;
        Result.SoloLiveScoreSummary.SetData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B93;
        Result.SoloLiveScoreResult.SetData(/* … */);
        if (x20 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B93;
        UnityEngine.GameObject.SetActive(/* … */);
        Result.ScreenLayerFreeLiveResult.SetupFastRateFlick(/* … */);
        Result.ScreenLayerFreeLiveResult.SetupResultCharacter3D(/* … */);

    B92:
        return;

    B93:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerLiveResultBase.OnInitComponent(/* … */);
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.AddScreen(/* … */);

    B7:
        Result.ScreenLayerFreeLiveResult.ScreenInactiveAll(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        Result.ResultCharacter3D.MovePosition(/* … */);
        Result.ScreenLayerFreeLiveResult.SetActiveMusicSelectButton(/* … */);
        TailCall(Sekai.Result.ScreenLayerFreeLiveResult.SetActiveToEventTopButton);

    B11:
        UnresolvedCall();
    }

    public void OnRewardEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void OnScoreSummaryDetailEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        ScreenLayerLiveResultBase.OnScreenStart(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void ScreenInactiveAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B42;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        // cmp w10, w9
        if (ArmCondition.LO) goto B36;
        // cmp x8, x1
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B25:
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
        CallIndirect(x8);

    B32:
        if (x20 != 0) goto B43;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B36:
        UnresolvedCall();
        goto B41;

    B37:
        UnresolvedCall();
        goto B41;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B25;
        goto B32;

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetActiveMusicSelectButton(bool isActive)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w20 == 0) goto B12;
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return;

    B12:
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetActiveToEventTopButton(bool isActive)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w20 == 0) goto B12;
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return;

    B12:
        if (x21 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupFastRateFlick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Result.SoloLiveScoreResult.ShowFastRateFlick);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupResultCharacter3D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x20 == 0) goto B31;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w20, w9
        if (ArmCondition.HS) goto B32;
        if (x8 == 0) goto B14;
        goto B19;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        ResultUtility.GetLiveClearVoiceType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        Result.ResultCharacter3D.SetData(/* … */);
        ScreenLayerLiveResultBase.CheckFinishedScreenBootDone(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    protected override void SetupResultStateMachine(bool isPlayableEvent, bool isEventMaintenance)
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
        if (x0 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.SoloScoreSummaryState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.SoloScoreDetailState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
        CallConstructor<Result.State.SoloItemRewardState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.SoloExpRewardState>(/* … */);
        if (x21 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<Result.State.SoloEventResultState>(/* … */);
        if (x20 == 0) goto B12;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateProgressButtonText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        // cmp w10, #0
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B4:
        UnresolvedCall();
    }

    public Nullable<ScoreRank> get_CalculatedScoreRank()
    {
        return Result();
    }

    public EventResult get_EventResult()
    {
        return Result();
    }

    public ExpReward get_ExpReward()
    {
        return Result();
    }

    public bool get_IsPreliminaryTournament()
    {
        return Result();
    }

    public LiveReward get_LiveReward()
    {
        return Result();
    }

    public SoloLiveMusicInfo get_MusicInfo()
    {
        return Result();
    }

    public ResultCharacter3D get_ResultCharacterModel()
    {
        return Result();
    }

    public SoloLiveScoreResult get_SoloLiveScoreResult()
    {
        return Result();
    }

    public SoloLiveScoreSummary get_SoloLiveScoreSummary()
    {
        return Result();
    }

    public UserLiveClearResponse get_UserLiveClearResponse()
    {
        return Result();
    }

    private void set_CalculatedScoreRank(Nullable<ScoreRank> value)
    {
        return;
    }

    private void set_IsPreliminaryTournament(bool value)
    {
        return;
    }

}
