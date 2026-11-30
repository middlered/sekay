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
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void OnDissolution()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B20;

    B19:
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B23;

    B20:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B19;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();

    B23:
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B11;

    B10:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B14;

    B11:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();

    B14:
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
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
