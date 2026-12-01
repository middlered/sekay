// Sekai.RankLive.Matching.OtherScreenState
namespace Sekai.RankLive.Matching;

class OtherScreenState
{
    public OtherScreenState(ScreenLayerRankLiveMatching owner, MenuScreenType screenType, MatchingRootStateType backState)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B19;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B19:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B24:
        return;

    B13:
        UnresolvedCall();
    }

}
