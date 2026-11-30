// Sekai.Timeline.Common.MoveOffset.MoveOffsetImpl
namespace Sekai.Timeline.Common.MoveOffset;

class MoveOffsetImpl
{
    private static float CalcBeginToEndOffset(IMoveOffset moveOffset, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B16;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B16;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B16;

    B16:
        if (x9 == 0) goto B23;

    B17:

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;
        goto B23;

    B21:
        goto B24;

    B22:
        if (x9 != 0) goto B17;

    B23:
        UnresolvedCall();

    B24:
        CallIndirect(x8);
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s8, s9
        // fcmp s8, #0.0
        return Result();

    B31:
        UnresolvedCall();
    }

    private static float CalcGraphOffset(IMoveOffset moveOffset, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B17;
        goto B24;

    B14:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B15:
        return Result();

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B24;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B24;
        goto B24;

    B23:

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B31;

    B29:
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B30:
        CallIndirect(x8);
        if (x0 != 0) goto B29;

    B31:
        UnresolvedCall();
    }

    private static float CalcLoopOffset(IMoveOffset moveOffset, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B17;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;
        if (w8 != 0) goto B17;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B17;
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LT) goto B23;

    B22:

    B23:
        return Result();

    B24:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GE) goto B22;
        goto B23;

    B26:
        UnresolvedCall();
    }

    private static float CalcLoopedTimeOffsetParam(float offsetCycleDuration, float loopedTime)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static float CalcOffset(IMoveOffset moveOffset, float loopedTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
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
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B16;
        goto B23;

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B23;
        // fcmp s1, s2
        if (ArmCondition.LS) goto B23;
        goto B23;

    B22:

    B23:
        // fcmp s8, #0.0
        if (ArmCondition.MI) goto B34;
        if (w20 == 0) goto B34;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B34;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B36;

    B31:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B37;
        // cmp w0, #1
        if (ArmCondition.NE) goto B34;
        TailCall(Sekai.Timeline.Common.MoveOffset.MoveOffsetImpl.CalcLoopOffset);

    B34:
        return Result();

    B35:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.NE) goto B31;

    B36:
        TailCall(Sekai.Timeline.Common.MoveOffset.MoveOffsetImpl.CalcGraphOffset);

    B37:
        TailCall(Sekai.Timeline.Common.MoveOffset.MoveOffsetImpl.CalcBeginToEndOffset);
    }

}
