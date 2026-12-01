// Sekai.Core.Live.EnablePostEffectToCameraDecorationMixerBehaviour
namespace Sekai.Core.Live;

class EnablePostEffectToCameraDecorationMixerBehaviour
{
    public EnablePostEffectToCameraDecorationMixerBehaviour()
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
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B18;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B4;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B4;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B17;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        Core.Live.EnablePostEffectToCameraDecorationMixerBehaviour.GetClip(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp x19, #0
        return;
    }

    public void Setup(List<TimelineClip> clips)
    {
        TailCall(Unresolved);
    }

}
