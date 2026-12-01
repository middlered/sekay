// Sekai.Timeline.Common.ShaderProperty.MetaColorMixerBehaviour
namespace Sekai.Timeline.Common.ShaderProperty;

class MetaColorMixerBehaviour
{
    public MetaColorMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Timeline.Common.ShaderProperty.ShaderPropertyMetaControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override Color AddValue(Color value1, Color value2)
    {
        return Result();
    }

    protected override void ApplyAll(Color value, ControlGroupLayerType layerType = (ControlGroupLayerType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B5:
        Timeline.Common.ShaderProperty.MetaColorMixerBehaviour.ApplyValue(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B5;

    B6:
        return;
    }

    public override void ApplyRange(List<int> rangeIndexes, List<Color> processResults, ControlGroupLayerType layerType = (ControlGroupLayerType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w25, w8
        if (ArmCondition.NE) goto B9;
        // cmp w25, #1
        if (ArmCondition.LT) goto B9;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Timeline.Common.ShaderProperty.MetaColorMixerBehaviour.ApplyValue(/* … */);
        // cmp w25, w23
        if (ArmCondition.NE) goto B8;

    B9:
        return;
    }

    private void ApplyValue(int index, Color value, ControlGroupLayerType layerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if ((w20 & (1UL << 31)) != 0) goto B64;
        // cmp w0, w20
        if (ArmCondition.LE) goto B64;
        if (x22 == 0) goto B65;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B12;
        goto B64;

    B11:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B64;

    B12:
        goto B16;

    B13:
        UnresolvedCall();

    B14:
        CallIndirect(x8);

    B15:
        // cmp w23, w22
        if (ArmCondition.EQ) goto B64;

    B16:
        if (x24 == 0) goto B65;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B66;
        goto B15;

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B66:
        if (x9 == 0) goto B67;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B26;

    B67:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B15;

    B68:
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B31:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B44;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B39;
        if (w19 != 0) goto B15;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B69;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B52;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B58;

    B51:

    B52:
        CallIndirect(x8);
        if (x9 == 0) goto B13;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B54;
        goto B13;

    B57:

    B58:
        CallIndirect(x8);
        if (x9 == 0) goto B13;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;
        goto B13;

    B63:
        goto B14;

    B49:

    B69:
        goto B14;

    B64:
        return;

    B65:
        UnresolvedCall();
    }

    protected override Color MultiplyValue(Color value, float multiply)
    {
        return Result();
    }

}
