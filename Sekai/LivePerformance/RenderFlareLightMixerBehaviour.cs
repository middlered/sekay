// Sekai.LivePerformance.RenderFlareLightMixerBehaviour
namespace Sekai.LivePerformance;

class RenderFlareLightMixerBehaviour
{
    public RenderFlareLightMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B28;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B10:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B29;
        goto B14;

    B13:
        if (x8 == 0) goto B29;

    B14:
        // cmp w23, w9
        if (ArmCondition.GE) goto B26;
        if (x28 == 0) goto B29;
        if (x8 == 0) goto B18;
        // cmp w12, w11
        if (ArmCondition.HS) goto B24;

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x24 == 0) goto B29;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B13;
        goto B13;

    B24:
        // cmp x10, x9
        if (w8 != 0) goto B20;
        goto B19;

    B26:
        if (x22 == 0) goto B29;
        UnresolvedCall();

    B28:
        return;

    B29:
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

    public AnimationCurve get_IntensityFactorCurve()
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

    public void set_IntensityFactorCurve(AnimationCurve value)
    {
        TailCall(Unresolved);
    }

}
