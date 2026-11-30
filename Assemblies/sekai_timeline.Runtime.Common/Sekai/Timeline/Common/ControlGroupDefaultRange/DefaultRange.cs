// Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange
namespace Sekai.Timeline.Common.ControlGroupDefaultRange;

class DefaultRange
{
    public DefaultRange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private int CalcLoopIndex(int groupCount, int index)
    {
        return Result();
    }

    public DefaultRange DeepCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w22, #0
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w22, #1
        if (ArmCondition.EQ) goto B14;
        if (w22 != 0) goto B15;
        goto B15;

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        goto B15;

    B14:

    B15:
        UnresolvedCall();
        return Result();
    }

    public void GetRangeIndexes(int groupCount, double loopedTime, List<int> rangeIndexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        // cmp w20, #1
        if (ArmCondition.GE) goto B9;
        goto B20;

    B8:
        // cmp w20, #1
        if (ArmCondition.LT) goto B20;

    B9:
        // fcmp d8, #0.0
        if (ArmCondition.MI) goto B20;
        // cmp w8, #3
        if (ArmCondition.HI) goto B20;
        TailJumpIndirect(x10);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl.CalcOffset(/* … */);
        goto B17;

    B15:

    B16:
        UnresolvedCall();
        // cmp w20, w23
        if (ArmCondition.EQ) goto B20;

    B17:
        if (ArmCondition.MI) goto B15;
        // cmp w8, w20
        if (ArmCondition.LT) goto B16;
        goto B15;

    B20:
        return;
        goto B24;
        TailCall(Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange.GetTargetIndexesCustomGroup);

    B24:
        TailCall(Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange.GetTargetIndexesSerialOffset);
    }

    private void GetTargetIndexesAll(int groupCount, float loopedTime, List<int> indexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl.CalcOffset(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B10;
        if (x19 == 0) goto B11;
        goto B7;

    B5:

    B6:
        UnresolvedCall();
        // cmp w20, w22
        if (ArmCondition.EQ) goto B10;

    B7:
        if (ArmCondition.MI) goto B5;
        // cmp w8, w20
        if (ArmCondition.LT) goto B6;
        goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void GetTargetIndexesCustomGroup(int groupCount, float loopedTime, List<int> indexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B27;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B10;
        goto B27;

    B9:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B27;

    B10:
        Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl.CalcOffset(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B27;
        if (x21 == 0) goto B20;
        goto B15;

    B13:
        UnresolvedCall();

    B14:
        // cmp w19, w23
        if (ArmCondition.EQ) goto B27;

    B15:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        if (ArmCondition.MI) goto B18;
        // cmp w8, w19
        if (ArmCondition.LT) goto B13;

    B18:
        if (w9 == 0) goto B14;
        goto B13;

    B20:
        goto B23;

    B21:
        if (w8 != 0) goto B26;

    B22:
        // cmp w19, w21
        if (ArmCondition.EQ) goto B27;

    B23:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B22;
        if (ArmCondition.MI) goto B21;
        // cmp w8, w19
        if (ArmCondition.GE) goto B21;

    B26:
        UnresolvedCall();

    B27:
        return;
    }

    private void GetTargetIndexesSerialOffset(int groupCount, float loopedTime, bool isRepeat, List<int> indexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w24, #1
        if (ArmCondition.LT) goto B36;
        Timeline.Common.ControlGroupDefaultRange.DefaultRangeMoveOffsetImpl.CalcOffset(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B36;
        if (x21 == 0) goto B14;
        if ((w22 & (1UL << 0)) == 0) goto B28;
        goto B9;

    B7:
        UnresolvedCall();

    B8:
        // cmp w19, w22
        if (ArmCondition.EQ) goto B36;

    B9:
        // cmp w8, w9
        if (ArmCondition.GE) goto B8;
        if (ArmCondition.MI) goto B12;
        // cmp w8, w19
        if (ArmCondition.LT) goto B7;

    B12:
        if (w9 == 0) goto B8;
        goto B7;

    B14:
        if ((w22 & (1UL << 0)) != 0) goto B18;
        goto B24;

    B16:
        if (w10 != 0) goto B27;

    B17:
        // cmp w19, w9
        if (ArmCondition.EQ) goto B36;

    B18:
        // cmp w10, w8
        if (ArmCondition.GE) goto B17;
        if (ArmCondition.MI) goto B16;
        // cmp w10, w19
        if (ArmCondition.GE) goto B16;
        goto B27;

    B22:
        if (w10 != 0) goto B27;

    B23:
        // cmp w19, w9
        if (ArmCondition.EQ) goto B36;

    B24:
        // cmp w9, w8
        if (ArmCondition.GE) goto B23;
        if (ArmCondition.MI) goto B22;
        // cmp w10, w19
        if (ArmCondition.GE) goto B22;

    B27:
        UnresolvedCall();

    B28:
        goto B31;

    B29:
        UnresolvedCall();

    B30:
        // cmp w19, w22
        if (ArmCondition.EQ) goto B36;

    B31:
        // cmp w22, w8
        if (ArmCondition.GE) goto B30;
        if (ArmCondition.MI) goto B34;
        // cmp w8, w19
        if (ArmCondition.LT) goto B29;

    B34:
        if (w9 == 0) goto B30;
        goto B29;

    B36:
        return;
    }

    public int get_BeginOffsetIndex()
    {
        return Result();
    }

    public IReadOnlyList<int> get_CustomIndexes()
    {
        return Result();
    }

    public int get_EndOffsetIndex()
    {
        return Result();
    }

    public int get_IntervalRange()
    {
        return Result();
    }

    public bool get_IsLoopRange()
    {
        return Result();
    }

    public int get_OffsetIndex()
    {
        return Result();
    }

    public TimeSpan get_OffsetTimeSpan()
    {
        return Result();
    }

    public DefaultRangeMoveOffsetType get_RangeOffsetType()
    {
        return Result();
    }

    public DefaultRangeType get_RangeType()
    {
        return Result();
    }

    public int get_SerialRange()
    {
        return Result();
    }

}
