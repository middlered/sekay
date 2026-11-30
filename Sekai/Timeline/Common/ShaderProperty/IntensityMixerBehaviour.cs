// Sekai.Timeline.Common.ShaderProperty.IntensityMixerBehaviour
namespace Sekai.Timeline.Common.ShaderProperty;

class IntensityMixerBehaviour
{
    public IntensityMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Timeline.Common.ShaderProperty.ShaderPropertyControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override float AddValue(float value1, float value2)
    {
        return Result();
    }

    protected override void ApplyAll(float value, ControlGroupLayerType layerType = (ControlGroupLayerType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        Timeline.Common.ControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>.GetGroupCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B14;
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);
        Timeline.Common.ShaderProperty.IntensityMixerBehaviour.ApplyValue(/* … */);
        // cmp w22, w21
        if (ArmCondition.EQ) goto B14;

    B7:
        if (x23 == 0) goto B15;
        if (x9 == 0) goto B5;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;
        goto B5;

    B13:
        goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public override void ApplyRange(List<int> rangeIndexes, List<float> processResults, ControlGroupLayerType layerType = (ControlGroupLayerType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B17;
        if (x20 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w26, w8
        if (ArmCondition.NE) goto B17;
        // cmp w26, #1
        if (ArmCondition.LT) goto B17;
        goto B10;

    B8:
        UnresolvedCall();

    B9:
        CallIndirect(x8);
        Timeline.Common.ShaderProperty.IntensityMixerBehaviour.ApplyValue(/* … */);
        // cmp w23, w26
        if (ArmCondition.EQ) goto B17;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B18;
        if (x9 == 0) goto B8;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;
        goto B8;

    B16:
        goto B9;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void ApplyValue(IShaderProperty property, float value, ControlGroupLayerType layerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B17;
        if (w20 != 0) goto B11;
        if (x9 == 0) goto B33;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B8;
        goto B33;

    B11:
        return;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B23;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B29;

    B22:

    B23:
        CallIndirect(x8);
        if (x9 == 0) goto B33;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B25;
        goto B33;

    B28:

    B29:
        CallIndirect(x8);
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        TailJumpIndirect(x2);
    }

    protected override float MultiplyValue(float value, float multiplicationFactor)
    {
        return Result();
    }

}
