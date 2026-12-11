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
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.RankLive.Matching.MatchingView.HideFixOpponentView);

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
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B54:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        CardMemorialUtility.CanPlayMemorialAnimation(/* … */);
        CallConstructor<RankLive.Matching.FixOpponentView.PlayerViewData>(/* … */);
        if (x8 == 0) goto B24;
        CardMemorialUtility.CanPlayMemorialAnimation(/* … */);
        CallConstructor<RankLive.Matching.FixOpponentView.PlayerViewData>(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        RankLive.Matching.MatchingView.ShowFixOpponentViewAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        ScreenLayerRankLiveCellPhone.SwitchConfirmButtonState(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        goto B67;

    B66:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B70;

    B67:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B66;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B66;
        UnresolvedCall();

    B70:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        goto B48;

    B47:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B51;

    B48:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B47;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B47;
        UnresolvedCall();

    B51:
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
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B8;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

}
