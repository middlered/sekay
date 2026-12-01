// Sekai.Core.Streaming.ChromaticAberrationMixer
namespace Sekai.Core.Streaming;

class ChromaticAberrationMixer
{
    public ChromaticAberrationMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStop(Playable playable)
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
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B29;
        goto B15;

    B12:
        if (x0 == 0) goto B29;

    B13:

    B14:
        if (x8 == 0) goto B29;

    B15:
        // cmp w22, w8
        if (ArmCondition.GE) goto B24;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B14;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        // fcmp s3, s10
        if (ArmCondition.LE) goto B12;
        if (x0 == 0) goto B29;
        goto B13;

    B22:
        if (x8 == 0) goto B29;

    B23:
        goto B27;

    B24:
        if (w24 == 0) goto B28;
        if (x8 == 0) goto B29;

    B27:
        return;

    B28:
        if (x8 != 0) goto B23;

    B29:
        UnresolvedCall();
    }

    public ChromaticAberrationController get_ChromaticAberrationController()
    {
        return Result();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_ChromaticAberrationController(ChromaticAberrationController value)
    {
        TailCall(Unresolved);
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
