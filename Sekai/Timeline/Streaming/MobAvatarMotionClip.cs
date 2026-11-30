// Sekai.Timeline.Streaming.MobAvatarMotionClip
namespace Sekai.Timeline.Streaming;

class MobAvatarMotionClip
{
    public MobAvatarMotionClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Playables.PlayableBehaviour>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();
    }

    public MobAvatarMotionBehaviour get_Behaviour()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public override double get_duration()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;

    B3:
        return Result();
    }

    private void set_Behaviour(MobAvatarMotionBehaviour value)
    {
        TailCall(Unresolved);
    }

}
