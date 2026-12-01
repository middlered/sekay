// Sekai.LivePerformance.RenderColorLUTMixer
namespace Sekai.LivePerformance;

class RenderColorLUTMixer
{
    static RenderColorLUTMixer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public RenderColorLUTMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (w9 == 0) goto B47;

    B45:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B42;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B45;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B6:
        if (x0 == 0) goto B43;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B43;
        goto B11;

    B9:

    B10:
        if (x8 == 0) goto B43;

    B11:
        // cmp w22, w9
        if (ArmCondition.GE) goto B38;
        if (x26 == 0) goto B43;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.HS) goto B30;

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x23 == 0) goto B43;
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B10;
        // cmp w28, #1
        if (ArmCondition.EQ) goto B32;
        if (w28 != 0) goto B9;
        if (x23 == 0) goto B43;
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x26 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B43;
        goto B37;

    B30:
        // cmp x10, x9
        if (w8 != 0) goto B17;
        goto B16;

    B32:
        if (x8 == 0) goto B43;
        if (x23 == 0) goto B43;
        goto B10;

    B35:
        if (x8 == 0) goto B43;

    B37:
        goto B10;

    B38:
        if ((w27 & (1UL << 0)) == 0) goto B42;
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x8 == 0) goto B43;

    B42:
        return;

    B43:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public RenderColorLUT get_RenderColorLUT()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_RenderColorLUT(RenderColorLUT value)
    {
        TailCall(Unresolved);
    }

}
