// Sekai.Timeline.Common.ControlGroupProcessorImpl
namespace Sekai.Timeline.Common;

class ControlGroupProcessorImpl
{
    double Sekai_Timeline_Common_ControlGroupProcessorImpl__GetLoopedTime___Il2CppFullySharedGenericType_ (Sekai_Timeline_Common_IControlGroupSingleLayerSequence_TValue__o* sequence, double timeFromClipStart, const MethodInfo_1C224E8* method) // Native signature
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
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
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    double Sekai_Timeline_Common_ControlGroupProcessorImpl__GetLoopedTime___Il2CppFullySharedGenericType_ (System_Collections_Generic_IReadOnlyList_IControlGroupSingleLayerSequence_TValue___o* sequences, double timeFromClipStart, const MethodInfo_1C225A0* method) // Native signature
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if ((w9 & (1UL << 0)) == 0) goto B9;

    B4:
        if (x21 != 0) goto B20;
        goto B10;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w8 == 0) goto B42;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B43;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B22:
        if ((w9 & (1UL << 0)) == 0) goto B29;

    B23:
        if (x21 == 0) goto B30;

    B24:
        if (x8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Sum(/* … */);
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B28:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B29:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B46;

    B32:
        if ((w9 & (1UL << 0)) == 0) goto B47;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if (x8 != 0) goto B26;
        goto B25;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B42:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B46:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;
    }

    public static void GetProcessResult<TValue>(IControlGroupProcessor<TValue> processor, double loopedTime, int groupCount, List<int> rangeIndexes, List<TValue> clipResult)
    {
        if (x8 == 0) goto B3;
        // fcmp d8, #0.0
        // ccmp w21, #1, #8, pl
        if (ArmCondition.GE) goto B4;
        goto B20;

    B3:
        UnresolvedCall();
        // fcmp d8, #0.0
        // ccmp w21, #1, #8, pl
        if (ArmCondition.LT) goto B20;

    B4:
        if (x23 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B22;

    B19:
        CallIndirect(x8);
        if (x0 != 0) goto B12;

    B20:
        return;

    B21:

    B22:
        TailJumpIndirect(x5);

    B23:
        UnresolvedCall();
    }

    public static void GetRangeIndexes<TValue>(IControlGroupProcessor<TValue> processor, double loopedTime, int groupCount, List<int> rangeIndexes)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B2:
        // fcmp d8, #0.0
        // ccmp w20, #1, #8, pl
        if (ArmCondition.LT) goto B19;

    B3:
        if (x21 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B13;
        goto B19;

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B19;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B21;

    B18:
        UnresolvedCall();
        // fcmp d8, #0.0
        // ccmp w20, #1, #8, pl
        if (ArmCondition.GE) goto B3;

    B19:
        return;

    B20:

    B21:
        TailJumpIndirect(x4);

    B22:
        UnresolvedCall();
    }

    public static void GetSequenceIndexAndTime(IReadOnlyList<IControlGroupDuration> sequences, double loopedTime, out int sequenceIndex, out double loopedTimeFromSequenceStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B37;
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
        goto B37;

    B9:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B37;

    B10:
        goto B13;

    B11:

    B12:

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B20;
        goto B37;

    B19:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B37;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B27;
        goto B38;

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B38;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        goto B34;

    B33:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;

    B34:
        // fcmp d9, d8
        if (ArmCondition.HI) goto B12;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B12;

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    public static void ProcessSingleLayerClip<TValue>(IControlGroupSingleLayerClip<TValue> clip, double timeFromClipStart, int groupCount, List<int> rangeIndexes, List<TValue> clipResult)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x23 == 0) goto B27;
        // fcmp d8, #0.0
        // ccmp w21, #1, #8, pl
        if (ArmCondition.LT) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B27;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B27;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        UnresolvedCall();
        // fcmp d0, #0.0
        if (ArmCondition.MI) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (x20 == 0) goto B28;
        UnresolvedCall();
        Timeline.Common.ControlGroupProcessorImpl.GetRangeIndexes<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.Timeline.Common.ControlGroupProcessorImpl.GetProcessResult<__Il2CppFullySharedGenericType>);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public static void ProcessSingleLayerSequenceClip<TValue>(IControlGroupSingleLayerSequenceClip<TValue> clip, double timeFromClipStart, int groupCount, List<int> rangeIndexes, List<TValue> clipResult)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x23 == 0) goto B35;
        // fcmp d8, #0.0
        // ccmp w21, #1, #8, pl
        if (ArmCondition.LT) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B35;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B23;
        goto B35;

    B22:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B35;

    B23:
        Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp d0, #0.0
        if (ArmCondition.MI) goto B35;
        Timeline.Common.ControlGroupProcessorImpl.GetSequenceIndexAndTime(/* … */);
        if ((w24 & (1UL << 31)) != 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if (x20 == 0) goto B36;
        UnresolvedCall();
        Timeline.Common.ControlGroupProcessorImpl.GetRangeIndexes<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.ControlGroupProcessorImpl.GetProcessResult<__Il2CppFullySharedGenericType>(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
