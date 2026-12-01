// Sekai.Core.Live.CharacterHeightOverrideMixerBehaviour
namespace Sekai.Core.Live;

class CharacterHeightOverrideMixerBehaviour
{
    static CharacterHeightOverrideMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CharacterHeightOverrideMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    private void ApplyConstraintOffsets(float scaleRatio)
    {
        if (x8 == 0) goto B14;
        goto B3;

    B2:
        if (x8 == 0) goto B14;

    B3:
        // cmp w22, w9
        if (ArmCondition.GE) goto B13;
        if (x20 == 0) goto B14;
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;

    B7:
        if (x8 == 0) goto B14;
        // cmp w22, w9
        if (ArmCondition.HS) goto B15;
        if (x8 == 0) goto B14;
        // cmp x21, x9
        if (ArmCondition.HS) goto B15;
        UnityEngine.Animations.ParentConstraint.SetTranslationOffset(/* … */);
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp x21, w0, sxtw
        if (ArmCondition.LT) goto B7;
        goto B2;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void CacheOriginalState(CharacterModel characterModel)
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
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B4:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B6:
        if (w8 == 0) goto B43;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B11:
        if (w8 == 0) goto B46;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B16:
        if (w8 == 0) goto B49;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        goto B40;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B21:
        if (x20 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B51;
        goto B27;

    B26:
        if (x8 == 0) goto B51;

    B27:
        // cmp w25, w9
        if (ArmCondition.GE) goto B39;
        if (x23 == 0) goto B51;
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        UnresolvedCall();
        if (x24 == 0) goto B51;
        // cmp w25, w8
        if (ArmCondition.HS) goto B52;
        UnresolvedCall();
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B26;

    B33:
        if (x8 == 0) goto B51;
        // cmp w25, w9
        if (ArmCondition.HS) goto B52;
        UnityEngine.Animations.ParentConstraint.GetTranslationOffset(/* … */);
        if (x19 == 0) goto B51;
        // cmp x24, x8
        if (ArmCondition.HS) goto B52;
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp x24, w0, sxtw
        if (ArmCondition.LT) goto B33;
        goto B26;

    B39:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);

    B40:
        TailCall(Unresolved);

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B43:
        UnresolvedCall();
        goto B7;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B46:
        UnresolvedCall();
        goto B12;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B51:
        UnresolvedCall();

    B52:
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

    public void Initialize(CharacterTrackAsset<TClip>.State state, CharacterModel characterModel, TimelineClip[] clips)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CharacterHeightOverrideMixerBehaviour.CacheOriginalState);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;

    B4:
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        Core.Live.CharacterHeightOverrideMixerBehaviour.RefreshBindingIfChanged(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B10;

    B9:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B14;

    B10:
        if (x20 == 0) goto B21;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B9;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B16;
        goto B9;

    B14:
        Core.Live.CharacterHeightOverrideMixerBehaviour.ProcessOutsideClip(/* … */);

    B15:
        return;

    B16:
        if (x8 == 0) goto B18;
        // cmp w12, w11
        if (ArmCondition.HS) goto B19;

    B18:
        goto B20;

    B19:
        // cmp x10, x9

    B20:
        Core.Live.CharacterHeightOverrideMixerBehaviour.ProcessInsideClip(/* … */);
        goto B15;

    B21:
        UnresolvedCall();
    }

    private void ProcessInsideClip(CharacterHeightOverrideClip clip)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        if (x20 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B3;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        Core.Live.CharacterHeightOverrideMixerBehaviour.ApplyConstraintOffsets(/* … */);
        if (x8 == 0) goto B21;

    B18:
        // cmp x20, x9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B21;
        UTJ.SpringBone.SetSpringLengthScale(/* … */);
        if (x8 != 0) goto B18;

    B21:
        UnresolvedCall();

    B22:
        return;
    }

    private void ProcessOutsideClip()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Core.Live.CharacterHeightOverrideMixerBehaviour.RestoreHeightOverride(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        return;
    }

    private void RefreshBindingIfChanged(CharacterModel currentModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        Core.Live.CharacterHeightOverrideMixerBehaviour.RestoreHeightOverride(/* … */);
        Core.Live.CharacterHeightOverrideMixerBehaviour.CacheOriginalState(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        return;
    }

    private void RestoreConstraintOffsets()
    {
        if (x8 == 0) goto B14;
        goto B3;

    B2:
        if (x8 == 0) goto B14;

    B3:
        // cmp w22, w9
        if (ArmCondition.GE) goto B13;
        if (x20 == 0) goto B14;
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;

    B7:
        if (x8 == 0) goto B14;
        // cmp w22, w9
        if (ArmCondition.HS) goto B15;
        if (x8 == 0) goto B14;
        // cmp x21, x9
        if (ArmCondition.HS) goto B15;
        UnityEngine.Animations.ParentConstraint.SetTranslationOffset(/* … */);
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp x21, w0, sxtw
        if (ArmCondition.LT) goto B7;
        goto B2;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void RestoreHeightOverride()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B12;

    B11:
        return;

    B12:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        Core.Live.CharacterHeightOverrideMixerBehaviour.RestoreConstraintOffsets(/* … */);
        if (x8 == 0) goto B19;

    B16:
        // cmp x20, x9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B19;
        UTJ.SpringBone.SetSpringLengthScale(/* … */);
        if (x8 != 0) goto B16;

    B19:
        UnresolvedCall();
    }

    private void ScaleSpringBones(float ratio)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        UTJ.SpringBone.SetSpringLengthScale(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

}
