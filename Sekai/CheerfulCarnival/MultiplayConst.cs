// Sekai.CheerfulCarnival.MultiplayConst
namespace Sekai.CheerfulCarnival;

class MultiplayConst
{
    static MultiplayConst()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

}
