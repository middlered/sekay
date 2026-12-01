// Sekai.LivePerformance.CharacterConstraintMixerBehaviour
namespace Sekai.LivePerformance;

class CharacterConstraintMixerBehaviour
{
    public CharacterConstraintMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void InActivePlayerParentConstraint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B16:
        return;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B17:
        Utility.ConstraintUtility.RemoveParentConstraint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B14;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(UnityEngine.Transform.set_localRotation);

    B14:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        TailCall(Sekai.LivePerformance.CharacterConstraintMixerBehaviour.InActivePlayerParentConstraint);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.LivePerformance.CharacterConstraintMixerBehaviour.InActivePlayerParentConstraint);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B48;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B6:
        if (x8 == 0) goto B49;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (x0 == 0) goto B49;
        LivePerformance.CharacterConstraintTrack.UpdateCharacterBinding(/* … */);
        if (w8 != 0) goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        if (w8 == 0) goto B11;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B16:
        if (x8 == 0) goto B21;
        if (x22 == 0) goto B49;
        UnresolvedCall();
        if (w0 == 0) goto B24;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);
        goto B25;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(UnityEngine.Debug.LogError);

    B24:

    B25:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B47;

    B27:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B49;
        // cmp w23, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B32;
        // cmp w12, w11
        if (ArmCondition.HS) goto B39;

    B32:
        if (w8 != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B41;
        if (x24 == 0) goto B49;
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.ConstraintSource.set_weight(/* … */);
        if (x25 == 0) goto B49;
        UnresolvedCall();
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w23, w0
        if (ArmCondition.LT) goto B27;
        goto B44;

    B39:
        // cmp x10, x9
        if (w8 != 0) goto B34;
        goto B33;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Debug.LogError(/* … */);
        goto B48;

    B44:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B47;
        Utility.ConstraintUtility.AddParentConstraint(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Animations.ParentConstraint.set_locked(/* … */);
        goto B48;

    B47:
        LivePerformance.CharacterConstraintMixerBehaviour.InActivePlayerParentConstraint(/* … */);

    B48:
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void SetCharacterConstraintTrack(CharacterConstraintTrack characterConstraintTrack)
    {
        TailCall(Unresolved);
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

}
