// Sekai.Result.ScreenLayerChallengeLiveResult
namespace Sekai.Result;

class ScreenLayerChallengeLiveResult
{
    public ScreenLayerChallengeLiveResult()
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

    public void ChangeStateTo(ScreenLayerChallengeLiveResult.ResultState state)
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

    public UniTask CheckChallengeLivePlayDayReward()
    {
        // Async MoveNext: 916 bytes, 53 blocks, 23 conditional branches.
        // Async call: Sekai.DialogUtility.ShowChallengeLivePlayDayRewardDialogIfNeeded x1
        // Generated implementations: 2, 928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override bool IsPlayingResultVoice()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        ScreenLayerLiveResultBase.OnBoot(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UserChallengeLiveClearRequest>(/* … */);
        if (x22 == 0) goto B15;
        if (x20 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        Extensions.MusicCategoryExtensions.GetCategoryName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<PutUserChallengeLiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B15:
        UnresolvedCall();
    }

    public void OnEventResultEnd()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        if (x20 == 0) goto B13;

    B9:
        if (x19 == 0) goto B6;

    B10:
        TailCall(Sekai.ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B6:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerLiveResultBase.OnExited(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnFinishLiveClearAPI(APICore<UserChallengeLiveClearRequest, UserChallengeLiveClearResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B176;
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

    B176:
        if (x19 == 0) goto B173;
        if (x8 == 0) goto B173;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B172;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        if (x24 == 0) goto B173;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        ResultUtility.CalcScoreRank(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        ScreenLayerLiveResultBase.SetHasActiveEvent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        CallIndirect(x9);
        LiveSettingData.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x21 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x9 == 0) goto B173;
        if (x9 == 0) goto B173;
        if (x10 == 0) goto B173;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B173;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        if (w9 == 0) goto B268;
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x8 == 0) goto B269;

    B266:
        if (x27 != 0) goto B270;
        goto B173;

    B268:
        UnresolvedCall();
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        if (x8 != 0) goto B266;

    B269:
        if (x27 == 0) goto B173;

    B270:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B173;
        Result.SoloLiveMusicInfo.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ResultUtility.CheckLiveClear(/* … */);
        // cmp w26, #0
        UnresolvedCall();
        if (x0 == 0) goto B173;
        Result.SoloLiveScoreSummary.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x9 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x10 == 0) goto B173;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        UnresolvedCall();
        CallConstructor<Result.ChallengeLiveScoreResult.Data>(/* … */);
        if (x0 == 0) goto B173;
        Result.ChallengeLiveScoreResult.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        if (x0 == 0) goto B173;
        Result.ChallengeLiveScoreResult.SetupAutoLiveView(/* … */);
        goto B198;

    B46:
        if (x0 == 0) goto B173;
        Result.ChallengeLiveScoreResult.SetupNormalView(/* … */);

    B198:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B173;
        // cmp w8, #1
        if (ArmCondition.NE) goto B60;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x0 == 0) goto B173;
        Result.ChallengeLiveScoreResult.ShowFastRateFlick(/* … */);

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        CallConstructor<Result.LiveReward.Data>(/* … */);
        if (x0 == 0) goto B173;
        Result.LiveReward.SetData(/* … */);
        UnresolvedCall();
        CallConstructor<UserDeck>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x22 == 0) goto B173;
        UserDataManager.GetChallengeLiveSoloDeck(/* … */);
        CallConstructor<ChallengeLiveFinalConfirmDeckView.DeckData>(/* … */);
        if (x19 == 0) goto B173;
        if (w8 == 0) goto B174;
        if ((w8 & (1UL << 0)) != 0) goto B205;
        UnresolvedCall();

    B205:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B207;
        if (x8 == 0) goto B173;
        if (w9 == 0) goto B174;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B76;

    B207:

    B76:
        if (x21 == 0) goto B173;
        if (x19 == 0) goto B173;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B174;
        if ((w8 & (1UL << 0)) != 0) goto B211;
        UnresolvedCall();

    B211:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B213;
        if (x8 == 0) goto B173;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B174;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B214;

    B213:

    B214:
        if (x19 == 0) goto B173;
        // cmp w8, #2
        if (ArmCondition.LS) goto B174;
        if ((w8 & (1UL << 0)) != 0) goto B217;
        UnresolvedCall();

    B217:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B219;
        if (x8 == 0) goto B173;
        // cmp w9, #2
        if (ArmCondition.LS) goto B174;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B220;

    B219:

    B220:
        if (x19 == 0) goto B173;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B174;
        if ((w8 & (1UL << 0)) != 0) goto B223;
        UnresolvedCall();

    B223:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B225;
        if (x8 == 0) goto B173;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B174;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B226;

    B225:

    B226:
        if (x19 == 0) goto B173;
        // cmp w8, #4
        if (ArmCondition.LS) goto B174;
        if ((w8 & (1UL << 0)) != 0) goto B229;
        UnresolvedCall();

    B229:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B231;
        if (x8 == 0) goto B173;
        // cmp w9, #4
        if (ArmCondition.LS) goto B174;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B109;

    B231:

    B109:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        CallConstructor<Result.ExpReward.Data>(/* … */);
        if (x0 == 0) goto B173;
        Result.ExpReward.SetData(/* … */);
        if (x0 == 0) goto B125;
        MasterEvent.IsPlayableEvent(/* … */);
        if (w0 == 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B173;
        if ((w8 & (1UL << 0)) != 0) goto B235;
        UnresolvedCall();

    B235:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B119;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B121;

    B119:
        if (x27 == 0) goto B173;
        goto B175;

    B121:
        if (x27 == 0) goto B173;

    B175:
        UnresolvedCall();
        CallConstructor<Result.EventResult.Data>(/* … */);
        if (x0 == 0) goto B173;
        Result.EventResult.SetData(/* … */);

    B125:
        Result.ScreenLayerChallengeLiveResult.SetupResultCharacter3D(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B173;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        AdjustManager.TrackEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        if (x8 == 0) goto B173;
        // cmp w8, #1
        if (ArmCondition.NE) goto B153;
        _ = EventUtility.CheckExistInSession;
        if (w0 == 0) goto B153;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.GetEventState(/* … */);
        // cmp w8, #1
        if (ArmCondition.HI) goto B154;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultContent.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        goto B154;

    B153:

    B154:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B171;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        if (x21 == 0) goto B171;
        if ((w8 & (1UL << 0)) == 0) goto B171;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B173;
        if (x8 == 0) goto B173;
        InheritLimitData.Add(/* … */);

    B171:
        ScreenLayerLiveResultBase.CheckFinishedScreenBootDone(/* … */);

    B172:
        return;

    B173:
        UnresolvedCall();

    B174:
        UnresolvedCall();
    }

    public void OnRewardEnd()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B16:
        if (w8 == 0) goto B19;
        if (x20 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x20 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B23:
        ScreenLayerLiveResultBase.TransitionToHomeWithLoadingCover(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        ScreenLayerLiveResultBase.OnScreenStart(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        Result.ResultCharacter3D.MovePosition(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SetupResultCharacter3D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        ResultUtility.GetLiveClearVoiceType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        Result.ResultCharacter3D.SetData(/* … */);
        return;

    B18:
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
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.ChallengeLiveScoreSummaryState>(/* … */);
        if (x21 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.ChallengeLiveScoreDetailState>(/* … */);
        if (x21 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.ChallengeLiveItemRewardState>(/* … */);
        if (x21 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<Result.State.ChallengeLiveExpRewardState>(/* … */);
        if (x21 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<Result.State.ChallengeLiveEventResultState>(/* … */);
        if (x20 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public UniTask ShowChallengeStampDialog()
    {
        // Async MoveNext: 2008 bytes, 125 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ChallengeLivePlayDayRewardResultDialog.PlayAnimation x1
        // Async call: Sekai.ChallengeLivePlayDayRewardResultDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UserChallengeLiveClearResponse.get_ChallengeLivePlayDayRewardStatus x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowCharacterRankExpDialog()
    {
        // Async MoveNext: 1596 bytes, 98 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CharacterRankExpRewardDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowCharacterRankUpDialog()
    {
        // Async MoveNext: 1596 bytes, 98 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CharacterRankUpSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowCharacterRankUpRewardDialog()
    {
        // Async MoveNext: 2236 bytes, 123 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowStageUpDialog()
    {
        // Async MoveNext: 2208 bytes, 135 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ChallengeLiveStageUpSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Nullable<ScoreRank> get_CalculatedScoreRank()
    {
        return Result();
    }

    public ChallengeLiveScoreResult get_ChallengeLiveScoreResult()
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

    public LiveReward get_LiveReward()
    {
        return Result();
    }

    protected override ExpReward get_MemorialMovieExpReward()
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

    public SoloLiveScoreSummary get_SoloLiveScoreSummary()
    {
        return Result();
    }

    private void set_CalculatedScoreRank(Nullable<ScoreRank> value)
    {
        return;
    }

}
