// Sekai.LivePerformance.ImageSequenceMixerBehaviour
namespace Sekai.LivePerformance;

class ImageSequenceMixerBehaviour
{
    public ImageSequenceMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B20;
        // cmp w0, #1
        if (ArmCondition.LT) goto B20;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B21;
        // cmp w0, w9
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        if (x11 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x10 == 0) goto B15;
        // fcmp s0, s1
        // cmp w11, w10
        if (ArmCondition.HS) goto B22;
        if (x8 != 0) goto B16;
        goto B21;

    B15:
        if (x8 == 0) goto B21;

    B16:
        // cmp w12, w11
        if (ArmCondition.LO) goto B21;
        // cmp x10, x9
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Material.set_mainTexture(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void Setup(ImageSequenceTextureBuffer imageSequenceTextureBuffer)
    {
        TailCall(Unresolved);
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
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

}
