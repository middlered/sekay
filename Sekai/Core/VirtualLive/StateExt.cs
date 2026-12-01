// Sekai.Core.VirtualLive.StateExt
namespace Sekai.Core.VirtualLive;

class StateExt
{
    public static int CalculateCurrentStateIndex(IState[] states, long liveElapsedTime, float fadeOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        // cmp w20, #1
        if (ArmCondition.LT) goto B27;
        goto B26;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);
        // cmp w20, w8
        if (ArmCondition.GE) goto B21;

    B26:
        // cmp w20, #0
        // fcmp d0, d10
        if (x21 == 0) goto B23;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x0, x22
        if (ArmCondition.LE) goto B15;
        goto B27;

    B14:
        CallIndirect(x8);
        // cmp x0, x22
        if (ArmCondition.GT) goto B27;

    B15:
        if (x9 == 0) goto B5;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;
        goto B5;

    B20:
        goto B6;

    B21:

    B27:
        return Result();

    B23:
        UnresolvedCall();
    }

    public static long CalculateCurrentStateTime(IState[] states, long liveElapsedTime, float fadeOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B25;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);
        // cmp w22, w8
        if (ArmCondition.GE) goto B26;

    B25:
        // cmp w22, #0
        // fcmp d0, d10
        if (x21 == 0) goto B22;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x0, x19
        if (ArmCondition.LE) goto B15;
        goto B26;

    B14:
        CallIndirect(x8);
        // cmp x0, x19
        if (ArmCondition.GT) goto B26;

    B15:
        if (x9 == 0) goto B5;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;
        goto B5;

    B20:
        goto B6;

    B26:
        return Result();

    B22:
        UnresolvedCall();
    }

    public static long CalculateLiveTime(IState[] states, float fadeOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B19;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;

    B19:
        // cmp x22, #0
        // fcmp d0, d10
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B5;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;
        goto B5;

    B13:
        goto B6;

    B14:

    B20:
        return Result();

    B16:
        UnresolvedCall();
    }

}
