// Sekai.RankLive.Matching.FixOpponentState
namespace Sekai.RankLive.Matching;

class FixOpponentState
{
    public FixOpponentState(MatchingState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void HideMyView()
    {
        if (x0 == 0) goto B6;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void OnDissolution()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        CallConstructor<RankLive.Matching.FixOpponentView.PlayerViewData>(/* … */);
        if (x8 == 0) goto B24;
        CallConstructor<RankLive.Matching.FixOpponentView.PlayerViewData>(/* … */);
        if (x0 == 0) goto B24;
        _ = RankLive.Matching.MatchingState.MatchingView;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        RankLive.Matching.MatchingView.ShowFixOpponentViewAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        ScreenLayerRankLiveCellPhone.SwitchConfirmButtonState(/* … */);
        if (x0 == 0) goto B24;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        RankLive.Matching.FixOpponentAlphaClipController.add_OnStartFadeOut(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B15;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        RankLive.Matching.FixOpponentAlphaClipController.remove_OnStartFadeOut(/* … */);
        TailCall(Sekai.HeaderUtility.HideMenuButton);

    B15:
        UnresolvedCall();
    }

    private void OnFxStartFadeOut()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        RankLive.CommonView.HideAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.RankLive.Matching.MatchingState.ChangeTo);

    B8:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B4;
        _ = RankLive.Matching.MatchingState.MatchingView;
        if (x0 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

}
