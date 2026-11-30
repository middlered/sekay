// Sekai.CheerfulCarnival.EventSelectTeamState
namespace Sekai.CheerfulCarnival;

class EventSelectTeamState
{
    public EventSelectTeamState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowTutorialSlide);

    B4:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnFinishTutorialSlide()
    {
        // Generated implementations: 1, 244 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B20;

    B6:
        if (x0 == 0) goto B20;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        if (x20 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B19;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B17:
        return;

    B18:

    B19:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

}
