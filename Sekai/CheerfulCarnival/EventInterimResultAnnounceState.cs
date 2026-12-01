// Sekai.CheerfulCarnival.EventInterimResultAnnounceState
namespace Sekai.CheerfulCarnival;

class EventInterimResultAnnounceState
{
    public EventInterimResultAnnounceState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)
    {
        CallConstructor<CheerfulCarnival.EventTopBase>(/* … */);
        TailCall(Unresolved);
    }

    private void OnClickDialogOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = CheerfulCarnival.TeamResultController.NewestResultRewardData;
        if (x0 == 0) goto B17;
        _ = CheerfulCarnival.MasterCheerfulCarnivalResultReward.TermType;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CheerfulCarnival.TopController.ShowResult(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (w8 == 0) goto B15;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B11:
        if (x19 == 0) goto B17;

    B37:
        TailCall(Sekai.CheerfulCarnival.EventMainState.ChangeStateTo);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B37;

    B17:
        UnresolvedCall();
    }

    public override void OnEnterd(object[] args)
    {
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.EventInterimResultAnnounceState.<>c__DisplayClass2_0>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        CheerfulCarnival.EventTopBase.OnEnterd(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        ScreenLayerHeader.HideScreen(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CheerfulCarnival.TeamResultController.Setup(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CheerfulCarnival.TeamResultController.PlayAnimation(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = CheerfulCarnival.TeamResultController.OnSelectedScreenButton;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B18;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = CheerfulCarnival.TeamResultController.OnSelectedSkipButton;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B18;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B18:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        CheerfulCarnival.EventTopBase.OnExit(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CheerfulCarnival.TeamResultController.ClearRegisteredData(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = CheerfulCarnival.TeamResultController.OnSelectedScreenButton;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = CheerfulCarnival.TeamResultController.OnSelectedSkipButton;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B9:
        UnresolvedCall();
    }

}
