// Sekai.CheerfulCarnival.EventInterimResultAnnounceState
namespace Sekai.CheerfulCarnival;

class EventInterimResultAnnounceState
{
    public EventInterimResultAnnounceState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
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
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w0, w9
        if (ArmCondition.HS) goto B34;
        if (x0 == 0) goto B17;
        CheerfulCarnival.ResultScheduleUnit.ShowResult(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (w8 == 0) goto B15;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B11:
        if (x19 == 0) goto B17;

    B33:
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
        if (x19 != 0) goto B33;

    B17:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public override void OnEnterd(object[] args)
    {
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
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
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B18;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B18:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B9:
        UnresolvedCall();
    }

}
