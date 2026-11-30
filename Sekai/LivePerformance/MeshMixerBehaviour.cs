// Sekai.LivePerformance.MeshMixerBehaviour
namespace Sekai.LivePerformance;

class MeshMixerBehaviour
{
    public MeshMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B31;
        goto B8;

    B5:
        if (x0 == 0) goto B31;
        LivePerformance.MeshBehaviour.FollowingCharacter(/* … */);

    B7:
        if (x8 == 0) goto B31;

    B8:
        // cmp w22, w9
        if (ArmCondition.GE) goto B30;
        if (x28 == 0) goto B31;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B28;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x24 == 0) goto B31;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B7;
        if (x23 == 0) goto B31;
        if (x28 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x9 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B25:
        if (x10 == 0) goto B31;
        if (ArmCondition.NE) goto B25;
        goto B5;

    B28:
        // cmp x10, x9
        if (w8 != 0) goto B14;
        goto B13;

    B30:
        return;

    B31:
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

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
