// Sekai.Timeline.Common.ArrangeOffset.ArrangeOffsetImpl
namespace Sekai.Timeline.Common.ArrangeOffset;

class ArrangeOffsetImpl
{
    public static void CalcOffsets(IArrangeOffset arrangeOffset, int groupCount, List<int> rangeIndexes, List<float> arrangeOffsets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        // cmp w21, #1
        if (ArmCondition.LT) goto B13;
        if (x20 == 0) goto B13;
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x19 == 0) goto B13;

    B8:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B8;
        UnresolvedCall();
        // cmp w0, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        Timeline.Common.ArrangeOffset.ArrangeOffsetImpl.CalcOffsetsArrangedByControlGroupIndex(/* … */);

    B13:
        return;

    B15:
        Timeline.Common.ArrangeOffset.ArrangeOffsetImpl.CalcOffsetsArrangedByRange(/* … */);
        return;

    B14:
        Timeline.Common.ArrangeOffset.ArrangeOffsetImpl.CalcOffsetsArrangedByDivide(/* … */);
        return;
    }

    private static void CalcOffsetsArrangedByControlGroupIndex(List<float> arrangeOffsets, int groupCount, List<int> rangeIndexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;
        goto B9;

    B8:
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private static void CalcOffsetsArrangedByDivide(List<float> arrangeOffsets, IArrangeOffset arrangeOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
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
        // cmp w0, #1
        if (ArmCondition.GE) goto B16;
        goto B20;

    B15:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B20;

    B16:
        if (x19 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B19:
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B19;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private static void CalcOffsetsArrangedByRange(List<float> arrangeOffsets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w21, #1
        if (ArmCondition.LT) goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w20
        if (ArmCondition.NE) goto B5;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
