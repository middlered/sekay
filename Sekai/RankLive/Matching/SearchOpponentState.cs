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
        // Generated implementations: 1, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.RankLive.Matching.MatchingState.LeaveRoom);

    B6:
        UnresolvedCall();
    }

    public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        TailCall(Sekai.RankMatchUtility.SelfDisconnectBeforeLiveStart);
    }

    public void OnDissolution()
    {
        TailCall(Sekai.RankLive.Matching.SearchOpponentState.JoinRoom);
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
        if (x0 == 0) goto B70;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (x0 == 0) goto B37;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B37;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B70:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B37;
        RankLive.Matching.MatchingView.ShowSearchView(/* … */);
        RankLive.Matching.SearchOpponentState.JoinRoom(/* … */);
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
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
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B42;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B42;
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B42:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B18;
        TailCall(Sekai.RankLive.Matching.MatchingView.HideSearchView);

    B18:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        _ = UnityEngine.Time.deltaTime;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLive.Matching.SearchOpponentView.UpdateView);

    B5:
        UnresolvedCall();
    }

}
