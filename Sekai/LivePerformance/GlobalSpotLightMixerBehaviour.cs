// Sekai.LivePerformance.GlobalSpotLightMixerBehaviour
namespace Sekai.LivePerformance;

class GlobalSpotLightMixerBehaviour
{
    public GlobalSpotLightMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private TimelineClip GetClip(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B41;
        goto B12;

    B11:
        if (x19 == 0) goto B41;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x19 == 0) goto B43;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B11;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B11;
        if (x21 != 0) goto B32;
        goto B39;

    B31:
        if (x21 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x20 != 0) goto B46;
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(IEnumerable<TimelineClip> clips, SekaiGlobalSpotLight globalSpotLight)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        LivePerformance.GlobalSpotLightMixerBehaviour.GetClip(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B3;
        // cmp w12, w11
        if (ArmCondition.LO) goto B3;
        // cmp x10, x9
        if (ArmCondition.NE) goto B3;
        // cmp x9, x20
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B21;
        if (x22 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B21;
        goto B20;

    B17:
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B21;
        SekaiGlobalSpotLight.Reset(/* … */);

    B20:
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    public IEnumerable<TimelineClip> get_Clips()
    {
        return Result();
    }

    private void set_Clips(IEnumerable<TimelineClip> value)
    {
        TailCall(Unresolved);
    }

}
