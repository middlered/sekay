// Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl
namespace Sekai.Timeline.Common.ControlGroupDefaultRange;

class DefaultRangeMoveOffsetImpl
{
    private static int CalcBeginToEnd(IDefaultRangeMoveOffset rangeMoveOffset, int groupCount, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B16;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B16;

    B16:
        // fcmp s0, s1
        if (ArmCondition.LS) goto B23;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B25;

    B22:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B17;

    B23:
        return Result();

    B24:

    B25:
        CallIndirect(x8);
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B49;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        // fcmp s0, s1
        // cmp w8, w19
        return Result();

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        // fcmp s0, s1
        // cmp w20, w8
        return Result();

    B42:
        UnresolvedCall();
    }

    private static int CalcLoop(IDefaultRangeMoveOffset rangeMoveOffset, int groupCount, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        if (w8 != 0) goto B17;
        // fcmp s2, s3
        if (ArmCondition.LS) goto B17;
        // fcmp s1, s2
        if (ArmCondition.HI) goto B18;
        goto B27;

    B15:
        CallIndirect(x8);
        if (x0 != 0) goto B33;

    B35:

    B17:
        // fcmp s1, s2
        if (ArmCondition.LS) goto B27;

    B18:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        goto B25;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        // fcmp s0, s1
        return Result();

    B26:
        // fcmp s1, s2
        if (ArmCondition.HI) goto B18;

    B27:
        return Result();

    B32:
        UnresolvedCall();
    }

    public static int CalcOffset(IDefaultRangeMoveOffset rangeMoveOffset, int groupCount, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B12;

    B8:
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl.CalcBeginToEnd);

    B10:
        return Result();

    B11:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B8;

    B12:
        TailCall(Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl.CalcLoop);
    }

}
