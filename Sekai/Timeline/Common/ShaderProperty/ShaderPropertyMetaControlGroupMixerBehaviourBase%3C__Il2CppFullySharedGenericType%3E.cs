// Sekai.Timeline.Common.ShaderProperty.ShaderPropertyMetaControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common.ShaderProperty;

class ShaderPropertyMetaControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>
{
    protected ShaderPropertyMetaControlGroupMixerBehaviourBase()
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
        TailCall(Sekai.Timeline.Common.MetaControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public override int GetSubGroupMinCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B27;

    B8:
        goto B12;

    B30:
        UnresolvedCall();

    B31:
        CallIndirect(x9);
        // cmp w20, w0

    B11:
        // cmp w22, w21
        if (ArmCondition.EQ) goto B28;

    B12:
        if (x23 == 0) goto B29;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B32;
        goto B11;

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B11;

    B32:
        if (x9 == 0) goto B30;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;
        goto B30;

    B25:
        goto B31;

    B26:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B8;

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();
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
        goto B128;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B128;

    B7:
        if (x24 == 0) goto B128;
        if (x8 == 0) goto B128;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.ShaderProperty.ShaderPropertyMetaControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>.UpdateCurrentClipIndexes(/* … */);
        if (x8 == 0) goto B128;
        // cmp w8, #1
        if (ArmCondition.LT) goto B128;
        CallIndirect(x9);
        if (x8 == 0) goto B24;

    B14:
        // cmp w24, w8
        if (ArmCondition.GE) goto B25;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x26 == 0) goto B24;
        // cmp w24, w8
        if (ArmCondition.HS) goto B130;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B24;
        // cmp w24, w9
        if (ArmCondition.HS) goto B130;
        if (x8 == 0) goto B24;
        if (x26 == 0) goto B24;
        // cmp w24, w9
        if (ArmCondition.HS) goto B130;
        if (x8 != 0) goto B14;

    B24:
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w25, #1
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
        goto B36;

    B35:
        if (x8 == 0) goto B24;

    B36:
        // cmp x26, x8
        if (ArmCondition.GE) goto B116;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B35;
        if (x8 == 0) goto B24;
        // cmp x26, x9
        if (ArmCondition.HS) goto B130;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x24 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);
        if (x24 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B66;
        // cmp w2, #1
        if (ArmCondition.LT) goto B67;
        System.Array.Clear(/* … */);
        goto B67;

    B66:

    B67:
        Timeline.Common.ControlGroupProcessorImpl.GetRangeIndexes<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B35;
        if (x24 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B73;
        // cmp w2, #1
        if (ArmCondition.LT) goto B74;
        System.Array.Clear(/* … */);
        goto B74;

    B73:

    B74:
        Timeline.Common.ControlGroupProcessorImpl.GetProcessResult<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x26, x8
        if (ArmCondition.NE) goto B86;
        if (x24 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x9 == 0) goto B83;

    B81:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B81;

    B83:
        UnresolvedCall();
        goto B85;

    B84:

    B85:
        CallIndirect(x8);

    B86:
        // cmp w27, #1
        if (ArmCondition.LT) goto B35;
        goto B90;

    B88:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B89:
        // cmp w28, w27
        if (ArmCondition.EQ) goto B35;

    B90:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B89;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        // cmp x26, x9
        if (ArmCondition.HS) goto B130;
        if ((w10 & (1UL << 31)) != 0) goto B98;

    B98:
        CallIndirect(x8);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if (x24 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if ((w10 & (1UL << 31)) != 0) goto B103;

    B103:
        CallIndirect(x8);
        if ((w9 & (1UL << 31)) != 0) goto B88;
        goto B88;

    B105:
        if (x0 == 0) goto B24;

    B107:
        // cmp w24, w8
        if (ArmCondition.GE) goto B112;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w28
        if (ArmCondition.GT) goto B111;
        if (x0 != 0) goto B107;
        goto B24;

    B111:
        if (x0 == 0) goto B24;

    B112:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B24;
        if ((w9 & (1UL << 31)) != 0) goto B115;

    B115:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B89;

    B116:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        // cmp w27, #1
        if (ArmCondition.LT) goto B127;
        goto B121;

    B119:
        UnresolvedCall();

    B120:
        // cmp w27, w22
        if (ArmCondition.EQ) goto B127;

    B121:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B120;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B24;
        if ((w9 & (1UL << 31)) != 0) goto B119;
        goto B119;

    B127:
        CallIndirect(x9);

    B128:
        // cmp x9, x8
        if (ArmCondition.NE) goto B131;
        return;

    B130:
        UnresolvedCall();

    B131:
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

    protected IShaderPropertyMetaControlGroup get_Target()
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

    private void set_Target(IShaderPropertyMetaControlGroup value)
    {
        TailCall(Unresolved);
    }

}
