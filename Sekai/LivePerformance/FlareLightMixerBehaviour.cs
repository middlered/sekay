// Sekai.LivePerformance.FlareLightMixerBehaviour
namespace Sekai.LivePerformance;

class FlareLightMixerBehaviour
{
    public FlareLightMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B6:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B25;
        goto B10;

    B9:
        if (x8 == 0) goto B25;

    B10:
        // cmp w22, w9
        if (ArmCondition.GE) goto B22;
        if (x27 == 0) goto B25;
        if (x8 == 0) goto B14;
        // cmp w12, w11
        if (ArmCondition.HS) goto B20;

    B14:
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x23 == 0) goto B25;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B9;
        goto B9;

    B20:
        // cmp x10, x9
        if (w8 != 0) goto B16;
        goto B15;

    B22:
        if (x8 == 0) goto B25;

    B24:
        return;

    B25:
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

    public SekaiFlareLight get_FlareLight()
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

    public void set_FlareLight(SekaiFlareLight value)
    {
        TailCall(Unresolved);
    }

}
