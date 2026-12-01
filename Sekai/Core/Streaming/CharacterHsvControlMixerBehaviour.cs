// Sekai.Core.Streaming.CharacterHsvControlMixerBehaviour
namespace Sekai.Core.Streaming;

class CharacterHsvControlMixerBehaviour
{
    public CharacterHsvControlMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(RenderGlobalSettings settings)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B38;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B6:
        if (x8 == 0) goto B38;
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B31;
        goto B11;

    B9:

    B10:
        // cmp x25, x22
        if (ArmCondition.EQ) goto B26;

    B11:
        if (x8 == 0) goto B39;
        // cmp x22, x8
        if (ArmCondition.GE) goto B26;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B10;
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.HS) goto B40;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B19;
        // cmp w12, w11
        if (ArmCondition.HS) goto B24;

    B19:
        if (w8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x23 != 0) goto B9;
        goto B39;

    B24:
        // cmp x10, x9
        if (w8 != 0) goto B21;
        goto B20;

    B26:
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B31;
        if (x8 == 0) goto B39;
        // fcmp s9, s0
        if (ArmCondition.GE) goto B34;
        // cmp w9, #1
        if (ArmCondition.NE) goto B35;
        goto B36;

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x8 == 0) goto B39;
        goto B37;

    B34:
        goto B37;

    B35:

    B36:

    B37:

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void ResetHsvc()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void SaveOriginal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

}
