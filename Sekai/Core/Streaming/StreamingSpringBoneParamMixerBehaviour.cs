// Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour
namespace Sekai.Core.Streaming;

class StreamingSpringBoneParamMixerBehaviour
{
    static StreamingSpringBoneParamMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public StreamingSpringBoneParamMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (x8 == 0) goto B33;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B3:
        if (w8 == 0) goto B35;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B8:
        if (w8 == 0) goto B39;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B13:
        if (w8 == 0) goto B42;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B18:
        if (w8 == 0) goto B46;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B23:
        if (w8 == 0) goto B50;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B28:
        if (w8 == 0) goto B54;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B39:
        UnresolvedCall();
        goto B9;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;
    }

    private void ApplyBlendState(in StreamingSpringBoneParamMixerBehaviour.BlendState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s2, #0.0
        if (ArmCondition.LS) goto B6;
        // fcmp s2, s5
        if (ArmCondition.GE) goto B5;
        goto B6;

    B5:

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ApplyBoneParams(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ApplyBoneParams(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B14:
        // fcmp s2, #0.0
        if (ArmCondition.LS) goto B18;
        // fcmp s2, s5
        if (ArmCondition.GE) goto B17;
        goto B18;

    B17:

    B18:
        if (x9 == 0) goto B21;

    B20:
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private static void ApplyBoneParams(SpringBone[] bones, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] originals, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] written, in StreamingSpringBoneParamMixerBehaviour.FloatAccumulator stiffness, in StreamingSpringBoneParamMixerBehaviour.FloatAccumulator drag, in StreamingSpringBoneParamMixerBehaviour.FloatAccumulator windInfluence, Vector3 gravityOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B8;

    B6:

    B7:
        // cmp x27, x8
        if (ArmCondition.GE) goto B38;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        // cmp x27, x8
        if (ArmCondition.HS) goto B39;
        // fcmp s1, #0.0
        if (ArmCondition.LS) goto B17;
        // fcmp s1, s9
        if (ArmCondition.GE) goto B16;
        goto B17;

    B16:

    B17:
        if (x25 == 0) goto B31;
        // fcmp s5, #0.0
        if (ArmCondition.HI) goto B23;
        // fcmp s5, #0.0
        if (ArmCondition.HI) goto B27;

    B20:
        if (x23 == 0) goto B31;

    B21:
        // cmp x27, x8
        if (ArmCondition.LO) goto B6;
        goto B39;

    B23:
        // fcmp s5, s9
        if (ArmCondition.GE) goto B26;
        // fcmp s5, #0.0
        if (ArmCondition.LS) goto B20;
        goto B27;

    B26:
        // fcmp s5, #0.0
        if (ArmCondition.LS) goto B20;

    B27:
        // fcmp s5, s9
        if (ArmCondition.GE) goto B30;
        if (x23 != 0) goto B21;
        goto B31;

    B30:
        if (x23 != 0) goto B21;

    B31:
        UnresolvedCall();

    B32:
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        // cmp x21, x8
        if (ArmCondition.LT) goto B34;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private StreamingSpringBoneParamMixerBehaviour.BlendState CalcBlendState(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B49;
        goto B7;

    B4:

    B5:

    B6:
        // cmp x28, x23
        if (ArmCondition.EQ) goto B50;

    B7:
        if (x8 == 0) goto B51;
        // cmp x23, x8
        if (ArmCondition.GE) goto B50;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B6;
        if (x8 == 0) goto B51;
        // cmp x23, x9
        if (ArmCondition.HS) goto B52;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.HS) goto B28;

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x24 == 0) goto B51;
        if (w8 == 0) goto B39;
        // cmp w9, #1
        if (ArmCondition.NE) goto B30;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B31;

    B22:
        // cmp w9, #1
        if (ArmCondition.NE) goto B32;

    B23:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B33;

    B24:
        // cmp w9, #1
        if (ArmCondition.NE) goto B34;

    B25:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B35;

    B26:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B36;
        goto B47;

    B28:
        // cmp x10, x9
        if (w8 != 0) goto B17;
        goto B16;

    B30:
        // cmp w9, #1
        if (ArmCondition.NE) goto B22;

    B31:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B23;

    B32:
        // cmp w9, #1
        if (ArmCondition.NE) goto B24;

    B33:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B25;

    B34:
        // cmp w9, #1
        if (ArmCondition.NE) goto B26;

    B35:
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        goto B6;

    B39:
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B44;

    B41:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B45;
        goto B47;

    B43:
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;

    B44:
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;

    B45:
        goto B47;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B47:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        goto B5;

    B49:

    B50:
        return Result();

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    private void CaptureOriginals()
    {
        // Generated implementations: 2, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x8 == 0) goto B76;

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x8 == 0) goto B76;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B76;
        if (x21 == 0) goto B22;
        if (w8 == 0) goto B32;
        if (x22 != 0) goto B36;
        goto B33;

    B22:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B24:
        if (w8 == 0) goto B30;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B37;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B32:
        UnresolvedCall();
        if (x22 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B37:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;
        goto B45;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B42:
        if (x8 == 0) goto B76;
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        goto B51;

    B45:
        if (x8 == 0) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B47:
        if (w8 == 0) goto B74;

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.SaveOriginalParams(/* … */);
        UnresolvedCall();
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.SaveOriginalParams(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (w9 == 0) goto B59;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;

    B57:
        if (x10 == 0) goto B76;
        goto B63;

    B59:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:

    B63:
        if (w9 == 0) goto B67;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;

    B65:
        if (x10 == 0) goto B76;
        goto B71;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:

    B71:
        return;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B73:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B76:
        UnresolvedCall();
    }

    public void Initialize(Func<CharacterModel> characterModelGetter, TimelineClip[] clips, string trackName)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool IsBoneSourceChanged()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x8 == 0) goto B16;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B10;

    B9:
        return Result();

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B14:
        if (x8 == 0) goto B16;
        // cmp x8, x9
        return Result();

    B16:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.RestoreOriginalParams(/* … */);

    B2:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ReleaseRegistration(/* … */);
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B4;

    B6:
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.CalcBlendState(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.RestoreOriginalParams);

    B18:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;

    B20:
        if (w8 == 0) goto B25;

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B26;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B24:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ResolveCharacterModel(/* … */);
        if (w8 != 0) goto B21;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B26:
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.IsBoneSourceChanged(/* … */);
        if (w0 == 0) goto B29;
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.RestoreOriginalParams(/* … */);

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B30:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.BlendState.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B34;

    B32:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.TryBeginApply(/* … */);
        if (w0 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B34:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ApplyBlendState(/* … */);
        return;
    }

    private void ReleaseRegistration()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ResolveCharacterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        UnresolvedCall();
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ReleaseRegistration(/* … */);
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B17;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B25:
        UnresolvedCall();
        return;

    B26:
        UnresolvedCall();
    }

    private static void RestoreBoneParams(SpringBone[] bones, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] originals, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] written)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B40;
        // cmp w8, #1
        if (x20 == 0) goto B33;
        if (ArmCondition.LT) goto B39;
        goto B8;

    B6:

    B7:
        // cmp x24, x8
        if (ArmCondition.GE) goto B39;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        if (x22 == 0) goto B40;
        // cmp x24, x8
        if (ArmCondition.HS) goto B32;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B19;
        if (x21 == 0) goto B40;
        // cmp x24, x8
        if (ArmCondition.HS) goto B32;
        // fcmp s1, s0
        if (ArmCondition.EQ) goto B21;
        goto B23;

    B19:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B23;
        if (x21 == 0) goto B40;

    B21:
        // cmp x24, x9
        if (ArmCondition.HS) goto B32;

    B23:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B27;
        if (x21 == 0) goto B40;
        // cmp x24, x8
        if (ArmCondition.HS) goto B32;

    B27:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B7;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B7;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B7;
        if (x21 == 0) goto B40;
        // cmp x24, x9
        if (ArmCondition.LO) goto B6;

    B32:
        UnresolvedCall();

    B33:
        if (ArmCondition.LT) goto B39;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        // cmp x21, x8
        if (ArmCondition.LT) goto B35;

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    private void RestoreOriginalParams()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.ReleaseRegistration(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.RestoreBoneParams(/* … */);
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.RestoreBoneParams(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x9 == 0) goto B17;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B4;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B4;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B4;
        return;

    B17:
        UnresolvedCall();
    }

    private static StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] SaveOriginalParams(SpringBone[] bones)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x0 == 0) goto B11;

    B6:
        if (x11 == 0) goto B12;
        // cmp w9, w11
        if (ArmCondition.HS) goto B10;
        // cmp w9, w11
        if (ArmCondition.LT) goto B6;

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
    }

    private bool TryBeginApply()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x0 == 0) goto B8;

    B3:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        UnresolvedCall();
        Core.Streaming.StreamingSpringBoneParamMixerBehaviour.CaptureOriginals(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        return Result();
    }

}
