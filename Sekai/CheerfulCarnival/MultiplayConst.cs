// Sekai.CheerfulCarnival.MultiplayConst
namespace Sekai.CheerfulCarnival;

class MultiplayConst
{
    static MultiplayConst()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public MultiplayConst()
    {
        TailCall(System.Object..ctor);
    }

    public static float get_LivePhaseTransitionTimeoutSec()
    {
        _ = ClientConfig.CheerfulCarnival.LivePhaseTransitionTimeout;
        // fcmp s0, #0.0
        return Result();
    }

    public static float get_LiveStartWaitTimeoutSec()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = ClientConfig.CheerfulCarnival.LiveStartWaitTimeout;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        _ = ClientConfig.CheerfulCarnival.LiveStartWaitTimeout;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ClientConfig.CheerfulCarnival.LivePhaseTransitionTimeout;
        // fcmp s0, #0.0
        return Result();
    }

}
