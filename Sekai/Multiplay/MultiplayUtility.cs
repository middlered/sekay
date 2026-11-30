// Sekai.Multiplay.MultiplayUtility
namespace Sekai.Multiplay;

class MultiplayUtility
{
    public static int AddFlag(int multiPlayState, int multiPlayStateFlag)
    {
        return Result();
    }

    public static bool IsFlagValid(int multiPlayState, int multiPlayStateFlag)
    {
        // tst w1, w0
        return Result();
    }

    public static bool TryGetStampConnection(out IStampConnection stampConnection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x1 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B14;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x1 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B14;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

}
