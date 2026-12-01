// Sekai.Core.Live.SpringBoneControlMixerBehaviour
namespace Sekai.Core.Live;

class SpringBoneControlMixerBehaviour
{
    static SpringBoneControlMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SpringBoneControlMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    private void ApplyGlobalOverrides(SpringBoneControlClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B86;

    B6:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B71;
        if ((w22 & (1UL << 0)) == 0) goto B78;

    B60:
        if ((w23 & (1UL << 0)) == 0) goto B82;

    B61:
        if ((w8 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B68;
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B68;
        // fcmp s2, s3
        // fcmp s2, s0
        // fcmp s1, s0
        if (ArmCondition.MI) goto B89;

    B68:
        Core.Live.SpringBoneControlMixerBehaviour.SetSpringBoneParams(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.SetSpringBoneParams(/* … */);
        if (w21 != 0) goto B74;
        if (w22 != 0) goto B75;

    B70:
        if (w23 != 0) goto B27;
        goto B89;

    B71:
        if (w8 == 0) goto B77;
        if ((w22 & (1UL << 0)) != 0) goto B60;
        goto B78;

    B74:
        if (w22 == 0) goto B70;

    B75:
        if (w23 != 0) goto B27;
        goto B89;

    B77:
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B60;

    B78:
        if (w8 == 0) goto B81;
        if ((w23 & (1UL << 0)) != 0) goto B61;
        goto B82;

    B81:
        UnresolvedCall();
        if ((w23 & (1UL << 0)) != 0) goto B61;

    B82:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        if ((w8 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B86:
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:

    B27:

    B89:
        return;

    B41:
        UnresolvedCall();
    }

    private void ApplyPartsOverrides(SpringBoneControlClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B11;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B11;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.UpdatePartsSpringBones(/* … */);
        if (x0 == 0) goto B11;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B11;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B11;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.UpdatePartsSpringBones(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private HashSet<SpringBone> CreateBoneHashSet(SpringManager springManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B22;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        if (x20 == 0) goto B23;
        if (x22 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        if (x19 == 0) goto B17;
        goto B12;

    B11:
        // cmp x24, x8
        if (ArmCondition.GE) goto B22;

    B12:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B16:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B11;

    B17:

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;
        // cmp x20, x8
        if (ArmCondition.LT) goto B18;

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private void CreateHipOnlyArrays(SpringManager hipSpringManager, OriginalSpringParams[] hipOriginals, HashSet<SpringBone> excludeBones)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (x22 == 0) goto B69;
        if (x21 == 0) goto B14;
        if (x27 == 0) goto B14;
        // cmp w8, w9
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w24, #1
        if (ArmCondition.LT) goto B48;
        if (x20 == 0) goto B42;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B60;
        goto B27;

    B14:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B16:
        if (w8 == 0) goto B37;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B21:
        if (w8 == 0) goto B40;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        TailCall(Unresolved);

    B25:
        UnresolvedCall();

    B26:
        // cmp x24, x23
        if (ArmCondition.EQ) goto B48;

    B27:
        // cmp x23, x8
        if (ArmCondition.HS) goto B70;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        goto B32;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B32:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LO) goto B25;
        goto B70;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B37:
        UnresolvedCall();
        goto B17;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B42:

    B43:
        // cmp x21, x8
        if (ArmCondition.HS) goto B70;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B69;
        // cmp x24, x21
        if (ArmCondition.NE) goto B43;

    B48:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return;

    B51:
        goto B53;

    B52:
        // cmp x24, x22
        if (ArmCondition.EQ) goto B48;

    B53:
        // cmp x22, x8
        if (ArmCondition.HS) goto B70;
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        goto B58;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B58:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B52;
        goto B69;

    B60:
        goto B62;

    B61:
        // cmp x24, x22
        if (ArmCondition.EQ) goto B48;

    B62:
        // cmp x22, x8
        if (ArmCondition.HS) goto B70;
        if (w8 == 0) goto B66;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        goto B67;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;

    B67:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.HS) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
    }

    private TimelineClip GetClip(double time)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;

    B4:
        if (x19 == 0) goto B10;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B3;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B9;
        goto B3;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, SpringManager hipSpringManager, OriginalSpringParams[] hipOriginals, SpringManager neckSpringManager, OriginalSpringParams[] neckOriginals, TimelineClip[] clips, PlayableDirector director)
    {
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 == 0) goto B63;
        UnityEngine.Object.op_Equality(/* … */);
        if (x27 != 0) goto B21;
        goto B66;

    B63:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (x27 == 0) goto B66;

    B21:
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        Core.Live.SpringBoneControlMixerBehaviour.CreateBoneHashSet(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.CreateHipOnlyArrays(/* … */);
        if (w8 == 0) goto B67;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B68;
        goto B70;

    B66:
        return;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B70;

    B68:
        if (x20 == 0) goto B144;
        if (x1 != 0) goto B76;

    B70:
        if (x8 == 0) goto B129;
        if ((w8 & (1UL << 0)) == 0) goto B130;

    B72:
        if (w8 == 0) goto B131;

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:

    B76:
        UnresolvedCall();
        if (x19 != 0) goto B83;
        if (x8 == 0) goto B133;
        if ((w8 & (1UL << 0)) == 0) goto B134;

    B79:
        if (w8 == 0) goto B135;

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B144;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B128;
        if (x13 == 0) goto B137;
        if (x8 == 0) goto B143;

    B88:
        if (x8 == 0) goto B144;
        // cmp w21, w9
        if (ArmCondition.HS) goto B146;
        if (x8 == 0) goto B144;
        if (x24 == 0) goto B144;
        // cmp w11, w10
        if (ArmCondition.LO) goto B144;
        // cmp x9, x8
        if (ArmCondition.NE) goto B144;
        if (x22 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B96:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x22 == 0) goto B99;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B99:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x26 == 0) goto B144;
        if (x22 == 0) goto B103;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B103:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x26 == 0) goto B144;
        if (x22 == 0) goto B107;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B107:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x27 == 0) goto B144;
        if (x22 == 0) goto B111;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B111:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x28 == 0) goto B144;
        if (x22 == 0) goto B115;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B115:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x19 == 0) goto B144;
        if (x22 == 0) goto B118;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B118:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x20 == 0) goto B144;
        if (x22 == 0) goto B122;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B122:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        if (x9 == 0) goto B144;
        if (x22 == 0) goto B126;
        UnresolvedCall();
        if (x0 == 0) goto B151;

    B126:
        // cmp w21, w8
        if (ArmCondition.HS) goto B146;
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.NE) goto B88;

    B128:
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B129:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B72;

    B130:
        UnresolvedCall();
        if (w8 != 0) goto B73;

    B131:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B133:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B79;

    B134:
        UnresolvedCall();
        if (w8 != 0) goto B80;

    B135:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B137:
        if (x8 == 0) goto B144;
        if (w9 == 0) goto B146;
        if (x8 == 0) goto B144;
        if (x9 == 0) goto B144;
        // cmp w11, w10
        if (ArmCondition.LO) goto B144;
        // cmp x9, x8
        UnresolvedCall();

    B143:
        if (x8 != 0) goto B145;

    B144:
        UnresolvedCall();

    B145:
        if (w9 != 0) goto B16;

    B146:
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w12, w11
        if (ArmCondition.LO) goto B144;
        // cmp x10, x9
        if (ArmCondition.NE) goto B144;
        if (x19 == 0) goto B152;
        UnresolvedCall();
        if (x0 != 0) goto B152;

    B151:
        UnresolvedCall();
        UnresolvedCall();

    B152:
        if (w8 == 0) goto B146;
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B5:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B10;

    B6:
        if (x20 == 0) goto B23;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B5;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B16;
        goto B5;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:

    B15:
        return;

    B16:
        if (x1 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B15;
        Core.Live.SpringBoneControlMixerBehaviour.ApplyGlobalOverrides(/* … */);
        goto B15;

    B22:
        Core.Live.SpringBoneControlMixerBehaviour.ApplyPartsOverrides(/* … */);
        goto B15;

    B23:
        UnresolvedCall();
    }

    private void ProcessInsideClip(SpringBoneControlClip clip)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B5;
        TailCall(Sekai.Core.Live.SpringBoneControlMixerBehaviour.ApplyGlobalOverrides);

    B4:
        TailCall(Sekai.Core.Live.SpringBoneControlMixerBehaviour.ApplyPartsOverrides);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void ProcessOutsideClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void RestoreOriginalParams(SpringBone[] targetBones, OriginalSpringParams[] originals)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x19 == 0) goto B5;
        // cmp w8, w9
        // ccmp w8, #1, #8, eq
        if (ArmCondition.GE) goto B6;

    B5:
        return;

    B6:
        goto B8;

    B7:
        // cmp x22, x8
        if (ArmCondition.GE) goto B5;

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
        // cmp x22, x8
        if (ArmCondition.HS) goto B16;
        if (x21 == 0) goto B15;
        goto B7;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void SetSpringBoneParams(SpringBone[] targetBones, OriginalSpringParams[] originals, SpringBoneControlMixerBehaviour.SpringOverrideValues overrideValues)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        if (x20 == 0) goto B5;
        // cmp w8, w9
        // ccmp w8, #1, #8, eq
        if (ArmCondition.GE) goto B6;

    B5:
        return;

    B6:
        goto B9;

    B7:

    B8:
        // cmp x23, x8
        if (ArmCondition.GE) goto B5;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (x22 == 0) goto B25;
        if ((w9 & (1UL << 0)) == 0) goto B21;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        goto B23;

    B18:
        // cmp x23, x8
        if (ArmCondition.HS) goto B24;
        if (x22 == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B21:
        // cmp x23, x8
        if (ArmCondition.HS) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B23:
        // cmp x23, x9
        if (ArmCondition.LO) goto B7;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public void UnbindInitialize(CharacterTrackAsset<TClip>.State state)
    {
        TailCall(Unresolved);
    }

    private void UpdatePartsSpringBones(SpringBone[] targetBones, OriginalSpringParams[] originals, SpringBoneControlMixerBehaviour.SpringOverrideValues overrideValues, ref OriginalSpringParams beforeParams)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B36;
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B25;
        // fcmp s3, s4
        // fcmp s3, s0
        // fcmp s1, s0
        if (ArmCondition.MI) goto B36;

    B25:
        Core.Live.SpringBoneControlMixerBehaviour.SetSpringBoneParams(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        goto B36;

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B31:
        goto B35;

    B32:
        Core.Live.SpringBoneControlMixerBehaviour.RestoreOriginalParams(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:

    B36:
        return;
    }

}
