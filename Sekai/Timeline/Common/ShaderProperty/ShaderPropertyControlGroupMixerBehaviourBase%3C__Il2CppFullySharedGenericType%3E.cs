// Sekai.Timeline.Common.ShaderProperty.ShaderPropertyControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common.ShaderProperty;

class ShaderPropertyControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>
{
    protected ShaderPropertyControlGroupMixerBehaviourBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Timeline.Common.ControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override void OnSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (x22 != 0) goto B21;
        goto B12;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B22:
        if (x8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B28:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B24;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B135;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B135;

    B7:
        if (x24 == 0) goto B135;
        if (x8 == 0) goto B135;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.ShaderProperty.ShaderPropertyControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>.UpdateCurrentClipIndexes(/* … */);
        if (x8 == 0) goto B135;
        // cmp w8, #1
        if (ArmCondition.LT) goto B135;
        Timeline.Common.ControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>.GetGroupCount(/* … */);
        if (x8 == 0) goto B24;

    B14:
        // cmp w24, w8
        if (ArmCondition.GE) goto B25;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x26 == 0) goto B24;
        // cmp w24, w8
        if (ArmCondition.HS) goto B137;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B24;
        // cmp w24, w9
        if (ArmCondition.HS) goto B137;
        if (x8 == 0) goto B24;
        if (x26 == 0) goto B24;
        // cmp w24, w9
        if (ArmCondition.HS) goto B137;
        if (x8 != 0) goto B14;

    B24:
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (ArmCondition.EQ) goto B32;

    B29:
        UnresolvedCall();
        if (x24 == 0) goto B24;
        if ((w9 & (1UL << 31)) != 0) goto B28;
        goto B28;

    B32:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        goto B37;

    B35:

    B36:
        if (x8 == 0) goto B24;

    B37:
        // cmp x27, x8
        if (ArmCondition.GE) goto B123;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B36;
        if (x8 == 0) goto B24;
        // cmp x27, x9
        if (ArmCondition.HS) goto B137;
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        goto B46;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B46:
        if (x8 == 0) goto B24;
        // cmp x27, x9
        if (ArmCondition.HS) goto B137;
        if (x26 == 0) goto B35;
        if (x28 == 0) goto B24;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B53;

    B53:
        CallIndirect(x8);

    B54:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x9 == 0) goto B72;

    B70:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B70;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);
        if (x24 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B78;
        // cmp w2, #1
        if (ArmCondition.LT) goto B79;
        System.Array.Clear(/* … */);
        goto B79;

    B78:

    B79:
        Timeline.Common.ControlGroupProcessorImpl.GetRangeIndexes<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B36;
        if (x24 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B85;
        // cmp w2, #1
        if (ArmCondition.LT) goto B86;
        System.Array.Clear(/* … */);
        goto B86;

    B85:

    B86:
        Timeline.Common.ControlGroupProcessorImpl.GetProcessResult<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x27, x8
        if (ArmCondition.NE) goto B92;
        if (x24 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        UnresolvedCall();

    B92:
        // cmp w24, #1
        if (ArmCondition.LT) goto B36;
        goto B96;

    B94:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B95:
        // cmp w28, w24
        if (ArmCondition.EQ) goto B36;

    B96:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B95;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x24 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        // cmp x27, x9
        if (ArmCondition.HS) goto B137;
        if ((w10 & (1UL << 31)) != 0) goto B141;

    B141:
        CallIndirect(x8);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B112;
        if (x24 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if ((w10 & (1UL << 31)) != 0) goto B110;

    B110:
        CallIndirect(x8);
        if ((w9 & (1UL << 31)) != 0) goto B94;
        goto B94;

    B112:
        if (x0 == 0) goto B24;

    B114:
        // cmp w24, w8
        if (ArmCondition.GE) goto B119;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w28
        if (ArmCondition.GT) goto B118;
        if (x0 != 0) goto B114;
        goto B24;

    B118:
        if (x0 == 0) goto B24;

    B119:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B24;
        if ((w9 & (1UL << 31)) != 0) goto B122;

    B122:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B95;

    B123:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w24, #1
        if (ArmCondition.LT) goto B134;
        goto B128;

    B126:
        UnresolvedCall();

    B127:
        // cmp w24, w22
        if (ArmCondition.EQ) goto B134;

    B128:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B127;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B24;
        if ((w9 & (1UL << 31)) != 0) goto B126;
        goto B126;

    B134:
        CallIndirect(x9);

    B135:
        // cmp x9, x8
        if (ArmCondition.NE) goto B138;
        return;

    B137:
        UnresolvedCall();

    B138:
        UnresolvedCall();
    }

    private void UpdateCurrentClipIndexes(TimelineClip[] clips, double time, List<int> clipIndexes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);

    B8:
        // cmp w8, #1
        if (ArmCondition.GE) goto B11;
        goto B17;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B11:
        goto B13;

    B12:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;

    B13:
        if (x0 == 0) goto B18;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B12;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B12;
        UnresolvedCall();
        goto B12;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected ShaderPropertyControlGroupClipBase<TValue>[] get_Clips()
    {
        return Result();
    }

    protected ControlGroupLayerType get_LayerType()
    {
        return Result();
    }

    protected IShaderPropertyControlGroup get_Target()
    {
        return Result();
    }

    private void set_Clips(ShaderPropertyControlGroupClipBase<TValue>[] value)
    {
        TailCall(Unresolved);
    }

    private void set_LayerType(ControlGroupLayerType value)
    {
        return;
    }

    private void set_Target(IShaderPropertyControlGroup value)
    {
        TailCall(Unresolved);
    }

}
