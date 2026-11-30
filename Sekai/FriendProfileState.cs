// Sekai.FriendProfileState
namespace Sekai;

class FriendProfileState
{
    public FriendProfileState(ScreenLayerFriend owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void Sekai.FSM.IState.OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp x20, x10
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B18:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnExit()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return;

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenLayerFriend.ClosedProfile);

    B14:
        UnresolvedCall();
    }

}
