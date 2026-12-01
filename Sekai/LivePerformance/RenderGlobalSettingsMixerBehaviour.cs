// Sekai.LivePerformance.RenderGlobalSettingsMixerBehaviour
namespace Sekai.LivePerformance;

class RenderGlobalSettingsMixerBehaviour
{
    public RenderGlobalSettingsMixerBehaviour()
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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B40;

    B8:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;

    B10:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B41;
        goto B14;

    B13:
        if (x8 == 0) goto B41;

    B14:
        // cmp w23, w9
        if (ArmCondition.GE) goto B26;
        if (x28 == 0) goto B41;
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
        if (x24 == 0) goto B41;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B13;
        goto B13;

    B24:
        // cmp x10, x9
        if (w8 != 0) goto B20;
        goto B19;

    B26:
        if (x8 == 0) goto B28;
        // cmp w12, w11
        if (ArmCondition.HS) goto B31;

    B28:
        if (w8 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;
        goto B37;

    B31:
        // cmp x10, x9
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B33:
        if (x20 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (x19 != 0) goto B39;
        goto B41;

    B37:
        if (x19 == 0) goto B41;

    B39:

    B40:
        return;

    B41:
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

    public TrackAsset get_Track()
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

    public void set_Track(TrackAsset value)
    {
        TailCall(Unresolved);
    }

}
