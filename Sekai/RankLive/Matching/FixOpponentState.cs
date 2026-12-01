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
        if (x8 == 0) goto B6;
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
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        goto B40;

    B39:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B43;

    B40:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B39;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();

    B43:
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
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B30;

    B29:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B33;

    B30:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B29;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();

    B33:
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
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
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
