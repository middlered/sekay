// Sekai.RankLive.Matching.TopState
namespace Sekai.RankLive.Matching;

class TopState
{
    public TopState(ScreenLayerRankLiveMatching owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        // Generated implementations: 3, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B36;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B36;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        RankLive.CommonView.ShowAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        RankLive.Matching.TopState.UpdateIsValidSeason(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B36;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B36;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B36;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B25;
        MusicUtility.SafeRemoveScreenLayerMusicSelectBackground(/* … */);
        if (w8 == 0) goto B26;

    B23:
        if (x0 != 0) goto B27;
        goto B36;

    B25:
        UnresolvedCall();
        MusicUtility.SafeRemoveScreenLayerMusicSelectBackground(/* … */);
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B27:
        OutGameController.PlayBgm(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B35;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.RemoveScreen(/* … */);

    B35:
        TailCall(Sekai.HeaderUtility.ShowHeader);

    B36:
        UnresolvedCall();
    }

    public void OnExit()
    {
        // Async MoveNext: 1352 bytes, 108 blocks, 41 conditional branches.
        // Async call: Sekai.RankLive.Matching.TopView.HideAsync x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x3
        // Generated implementations: 2, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void OnUpdate()
    {
        return;
    }

    private TopView.ViewType UpdateIsValidSeason()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B48;

    B4:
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
        if (x0 == 0) goto B48;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B48;
        ScreenLayerHeader.SetScreenSubName(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = RankLive.Matching.ScreenLayerRankLiveMatching.ScreenViewData.IsValidSeason;
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        RankMatchUtility.GetEventState(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        RankMatchUtility.PlayableTimeWithIn(/* … */);
        // cmp w0, #0
        goto B18;

    B17:

    B18:
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x21 == 0) goto B48;
        RankLive.Matching.TopView.ShowAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w22 == 0) goto B47;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B48;
        if (x9 == 0) goto B48;
        if (x9 == 0) goto B48;
        UnresolvedCall();
        if (x26 == 0) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B48;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B33:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B36:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B49;
        UnresolvedCall();
        if (x24 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B40:
        // cmp w8, #2
        if (ArmCondition.LS) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B43:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B49;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B48;
        RankLive.Matching.TopView.SetNextPeriodText(/* … */);

    B47:
        return Result();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

}
