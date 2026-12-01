// Sekai.Core.Live.MusicItemScaleOverrideMixerBehaviour
namespace Sekai.Core.Live;

class MusicItemScaleOverrideMixerBehaviour
{
    public MusicItemScaleOverrideMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(MusicItemModel musicItemModel, TimelineClip[] clips)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B20;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B21;
        // cmp w0, w9
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B18;

    B12:
        goto B19;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B20;
        if (x0 == 0) goto B21;
        Core.MusicItemModel.RestoreScaleOverride(/* … */);
        goto B20;

    B18:
        // cmp x10, x9

    B19:
        Core.Live.MusicItemScaleOverrideMixerBehaviour.ProcessInsideClip(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void ProcessInsideClip(MusicItemScaleOverrideClip clip)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B3;
        if (x0 == 0) goto B12;
        Core.MusicItemModel.ApplyScaleOverride(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ProcessOutsideClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B5;
        if (x0 == 0) goto B6;
        Core.MusicItemModel.RestoreScaleOverride(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
