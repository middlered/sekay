// Sekai.Core.Streaming.FollowingEffectClip
namespace Sekai.Core.Streaming;

class FollowingEffectClip
{
    public FollowingEffectClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Streaming.FollowingEffectBehaviour>(/* … */);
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
        if (x0 == 0) goto B10;
        Core.Streaming.FollowingEffectBehaviour.SetEffectInstance(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public void SetFollowTarget(Transform followTarget)
    {
        TailCall(Unresolved);
    }

    public void SetFollowTargetResolver(Func<Transform> resolver)
    {
        TailCall(Unresolved);
    }

    public void SetHasFadeOut(bool hasFadeOut)
    {
        return;
    }

    public GameObject get_EffectObject()
    {
        return Result();
    }

    public Action get_OnDestroyCallback()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_EffectObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_OnDestroyCallback(Action value)
    {
        TailCall(Unresolved);
    }

}
