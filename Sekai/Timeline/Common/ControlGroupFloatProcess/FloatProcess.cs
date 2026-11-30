// Sekai.Timeline.Common.ControlGroupFloatProcess.FloatProcess
namespace Sekai.Timeline.Common.ControlGroupFloatProcess;

class FloatProcess
{
    public FloatProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Timeline.Common.TimeSpan.TimeSpan>(/* … */);
        UnresolvedCall();
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public FloatProcess DeepCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.AnimationCurve.keys;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        if (x0 == 0) goto B8;

    B4:
        _ = UnityEngine.AnimationCurve.keys;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        UnresolvedCall();
        CallConstructor<Timeline.Common.ControlGroupFloatProcess.FloatProcess>(/* … */);
        if (x21 == 0) goto B9;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        Timeline.Common.TimeSpan.TimeSpan.DeepCopy(/* … */);
        goto B11;

    B7:
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();
        CallConstructor<Timeline.Common.ControlGroupFloatProcess.FloatProcess>(/* … */);
        if (x21 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Timeline.Common.TimeSpan.TimeSpan>(/* … */);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void GetProcessResult(int groupCount, double loopedTime, List<int> rangeIndexes, List<float> clipResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.LT) goto B28;
        // fcmp d8, #0.0
        if (ArmCondition.MI) goto B28;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (w8 == 0) goto B10;
        if (x23 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B10:
        if (x21 == 0) goto B31;
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B14:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;
        goto B28;

    B16:

    B17:
        Timeline.Common.ArrangeOffset.ArrangeOffsetImpl.CalcOffsets(/* … */);
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B31;
        // cmp w8, w9
        if (ArmCondition.NE) goto B28;
        Timeline.Common.MoveOffset.MoveOffsetImpl.CalcOffset(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        if (x20 == 0) goto B29;

    B23:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B31;
        UnresolvedCall();
        // cmp w26, #0
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B23;
        goto B28;

    B27:
        // cmp w8, #0
        if (ArmCondition.GT) goto B31;

    B28:
        return;

    B29:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        // cmp w21, #0
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        UnresolvedCall();
    }

    public ArrangeOffsetType get_ArrangeOffsetType()
    {
        return Result();
    }

    public float get_BaseOffset()
    {
        return Result();
    }

    public float get_BeginOffset()
    {
        return Result();
    }

    public AnimationCurve get_Curve()
    {
        return Result();
    }

    public int get_DivideGroupSize()
    {
        return Result();
    }

    public float get_EndOffset()
    {
        return Result();
    }

    public AnimationCurve get_GraphOffset()
    {
        return Result();
    }

    public bool get_IsInverse()
    {
        return Result();
    }

    public int get_LoopApplyPositionDivideAmount()
    {
        return Result();
    }

    public MoveOffsetType get_MoveOffsetType()
    {
        return Result();
    }

    public TimeSpan get_OffsetCycleTimeSpan()
    {
        return Result();
    }

    public float get_Value()
    {
        return Result();
    }

    public ValueType get_ValueType()
    {
        return Result();
    }

}
