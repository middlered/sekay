// Sekai.RankLive.Matching.SearchOpponentState
namespace Sekai.RankLive.Matching;

class SearchOpponentState
{
    public SearchOpponentState(MatchingState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void JoinRoom()
    {
        // Generated implementations: 1, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.RankLive.Matching.MatchingState.SafeRejoinRoom);

    B6:
        UnresolvedCall();
    }

    public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        TailCall(Sekai.RankMatchUtility.SelfDisconnectBeforeLiveStart);
    }

    public void OnDissolution()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.RankLive.Matching.MatchingState.SafeRejoinRoom);

    B11:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B61;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (x0 == 0) goto B37;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B37;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B61:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B37;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x21 == 0) goto B37;
        RankLive.Matching.MatchingView.ShowSearchView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B37;
        RankLive.Matching.MatchingState.SafeRejoinRoom(/* … */);
        if (x0 == 0) goto B37;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B37;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        MusicUtility.SafeRemoveScreenLayerMusicSelectBackground(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x0 == 0) goto B37;
        OutGameController.PlayBgm(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B32;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.RemoveScreen(/* … */);

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B37;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        TailCall(Sekai.ScreenLayerHeader.ShowBackUIScreen);

    B37:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B18;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B35;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B35:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B18;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B18;
        TailCall(Sekai.RankLive.Matching.MatchingView.HideSearchView);

    B18:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B5;
        _ = RankLive.Matching.MatchingState.MatchingView;
        _ = UnityEngine.Time.deltaTime;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLive.Matching.SearchOpponentView.UpdateView);

    B5:
        UnresolvedCall();
    }

}
