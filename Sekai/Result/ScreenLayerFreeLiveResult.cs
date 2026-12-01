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

    private UniTaskVoid ExecuteCustomScoreReviewAsync()
    {
        // Async MoveNext: 2016 bytes, 116 blocks, 47 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x3
        // Async call: Sekai.Service.CustomMusicScoreReviewService..ctor x1
        // Async call: Sekai.Service.CustomMusicScoreReviewService.ExecuteAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 2028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public override bool IsPlayingResultVoice()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private UniTaskVoid OnAllStateEnd()
    {
        // Async MoveNext: 1100 bytes, 65 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AutoLiveUtility.CheckAndNextLive x1
        // Async call: Sekai.AutoLiveUtility.IsRunningConsecutiveAutoLive x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.TryNavigateToMusicScoreMaker x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 2988 bytes, 224 blocks, 68 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x17
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x2
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.APIExecutor.get_Instance x2
        // Async call: Sekai.Extensions.MusicCategoryExtensions.GetCategoryName x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.SetActive x1
        // Async call: Sekai.MusicUtility.GetUserMusicResult x2
        // Async call: Sekai.PreliminaryTournamentUtility.GetPreliminaryTournamentResult x1
        // Async call: Sekai.PutPreliminaryTournamentLiveClearAPI..ctor x1
        // Async call: Sekai.PutUserLiveClearAPI..ctor x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.<>n__0 x1
        // Async call: Sekai.Result.ScreenLayerFreeLiveResult.SetupEventBreakTimeGauge x1
        // Async call: Sekai.ResultUtility.GetUnreadPlayedCutInVoiceGroupIds x1
        // Async call: Sekai.UserLiveCharacterArchiveVoiceModel..ctor x1
        // Async call: Sekai.UserLiveClearRequest..ctor x1
        // Async call: Sekai.UserPreliminaryTournamentLiveClearRequest..ctor x1
        // Async call: System.Array.Find<__Il2CppFullySharedGenericType> x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Events.UnityAction..ctor x2
        // Async call: UnityEngine.Events.UnityEvent.AddListener x2
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x2
        // Generated implementations: 3, 3048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickMusicScoreReviewButton(bool isReview)
    {
        return;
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if ((w8 & (1UL << 0)) != 0) goto B173;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B173:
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
        if (x9 == 0) goto B134;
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
        if (w9 != 0) goto B179;
        UnresolvedCall();

    B179:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x8 == 0) goto B134;
        if (x22 == 0) goto B190;
        if (x8 == 0) goto B183;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B190;

    B183:
        if (x8 == 0) goto B190;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B134;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B188;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B189;

    B188:

    B189:

    B190:
        if (x25 == 0) goto B134;
        // cmp x22, #0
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B207;
        if (x21 == 0) goto B134;
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;
        goto B212;

    B207:
        if (x21 == 0) goto B134;
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B134;

    B212:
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
        if (x0 == 0) goto B166;
        MasterEvent.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B166;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B134;
        if ((w8 & (1UL << 0)) != 0) goto B163;
        UnresolvedCall();

    B163:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        goto B78;

    B77:

    B78:
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B81;
        if (x22 == 0) goto B134;
        goto B135;

    B81:
        if (x22 == 0) goto B134;

    B135:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        CallConstructor<Result.EventResult.Data>(/* … */);
        if (x0 == 0) goto B134;
        Result.EventResult.SetData(/* … */);

    B166:
        Result.ScreenLayerFreeLiveResult.SetupResultCharacter3D(/* … */);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        // cmp w8, #1
        if (ArmCondition.NE) goto B100;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B100;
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
        if (x8 == 0) goto B216;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x21 == 0) goto B216;
        if ((w8 & (1UL << 0)) == 0) goto B216;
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
        InheritLimitData.Add(/* … */);

    B216:
        if (x8 == 0) goto B134;
        if (x24 == 0) goto B238;
        if (x25 == 0) goto B220;
        Utility.UserDataUtility.GetResolvedDisplayUserName(/* … */);
        goto B236;

    B220:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B134;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B234;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorProfile(/* … */);
        if (x0 == 0) goto B230;
        if (x21 == 0) goto B230;
        if (x22 == 0) goto B231;

    B227:
        if (x23 == 0) goto B232;

    B228:
        if (x8 != 0) goto B235;
        goto B134;

    B230:
        if (x22 != 0) goto B227;

    B231:
        if (x23 != 0) goto B228;

    B232:
        if (x8 != 0) goto B235;
        goto B134;

    B234:
        if (x8 == 0) goto B134;

    B235:

    B236:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B134;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.Setup(/* … */);
        if (x8 == 0) goto B134;

    B238:
        if (x8 == 0) goto B132;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if ((w8 & (1UL << 0)) != 0) goto B132;
        if (x8 == 0) goto B134;
        if (x0 == 0) goto B134;
        ApiData.CustomMusicScoreLiveResultResponse.GetCustomScoreId(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B132;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        if (x8 == 0) goto B134;
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B134;
        if (w8 != 0) goto B252;
        UnresolvedCall();

    B252:
        MusicUtility.GetCustomMusicScorePlayResult(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B134;
        UserDataManager.UpdateCustomMusicScorePlayResult(/* … */);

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
        // Generated implementations: 2, 336 bytes total.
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
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x21 == 0) goto B93;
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
        if (x22 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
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
        if (x9 == 0) goto B93;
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
        if (w8 == 0) goto B137;
        if (x24 != 0) goto B67;
        goto B64;

    B137:
        UnresolvedCall();
        if (x24 != 0) goto B67;

    B64:
        if (w9 != 0) goto B138;
        UnresolvedCall();

    B138:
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
        if (w8 != 0) goto B140;
        UnresolvedCall();

    B140:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x27 == 0) goto B93;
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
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
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B9;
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B0;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B0:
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

    B54:
        if (x9 == 0) goto B55;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B55:
        UnresolvedCall();
        goto B56;

    B30:

    B56:
        CallIndirect(x9);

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
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B54;
        goto B32;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetActiveMusicScoreReviewButton(bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp x21, x8
        if (ArmCondition.NE) goto B13;

    B11:
        if (x0 == 0) goto B18;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.SetActive);

    B13:
        if (w20 == 0) goto B16;
        if (x0 == 0) goto B18;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.ShowAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        if (x0 == 0) goto B18;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.HideAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B18:
        UnresolvedCall();
    }

    public void SetActiveMusicSelectButton(bool isActive)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B2:
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        return;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B2;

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
        // Generated implementations: 1, 32 bytes total.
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

    public void SetupEventBreakTimeGauge()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventBreakTimeController.Initialize);

    B5:
        UnresolvedCall();
    }

    private void SetupFastRateFlick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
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
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B33:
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
        if ((w8 & (1UL << 0)) != 0) goto B6;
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

    B6:
        return;

    B12:
        UnresolvedCall();
    }

    public void ShowDialogIfEventBreakPointMaxed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x8 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLiveResultBase.ShowDialogIfEventBreakPointMaxed);

    B8:
        UnresolvedCall();
    }

    public void ShowEventBreakTimeGauge()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.EventBreakTimeController.ShowGaugeWithRefresh);

    B3:
        UnresolvedCall();
    }

    private bool TryNavigateToMusicScoreMaker()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B13;

    B6:
        if (x8 == 0) goto B13;

    B7:
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B10;
        if (x1 != 0) goto B16;

    B10:
        if (x8 == 0) goto B13;
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.TryNavigateToMusicScoreInfo(/* … */);
        if (x19 != 0) goto B17;
        goto B18;

    B13:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.TryNavigateToMusicScoreInfo(/* … */);
        if (x19 != 0) goto B17;
        goto B18;

    B15:

    B16:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.TryNavigateToMusicScoreInfo(/* … */);
        if (x19 == 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        return Result();

    B19:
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

    public bool get_UsedCustomMusicScore()
    {
        if (x8 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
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

    // Generated implementations without a unique parent method: 1.
}
