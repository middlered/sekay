// Sekai.Mysekai.Timeline.FixtureIdleAnimationLoopFlagTrack
namespace Sekai.Mysekai.Timeline;

class FixtureIdleAnimationLoopFlagTrack
{
    public FixtureIdleAnimationLoopFlagTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B8;
        // cmp w13, w12
        if (ArmCondition.HS) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x23 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B15:
        UnresolvedCall();
        goto B19;

    B16:
        // cmp x11, x10
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B18:
        if (w8 == 0) goto B15;

    B19:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public FixtureIdleAnimation GetBindingObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B8:

    B9:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;
        return Result();

    B10:
        // cmp x9, x8
        return Result();

    B11:
        UnresolvedCall();
    }

}
