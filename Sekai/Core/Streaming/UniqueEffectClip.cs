// Sekai.Core.Streaming.UniqueEffectClip
namespace Sekai.Core.Streaming;

class UniqueEffectClip
{
    public UniqueEffectClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
        UnresolvedCall();
        UnityEngine.AnimationCurve.EaseInOut(/* … */);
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
        if (x0 == 0) goto B11;
        Core.Streaming.UniqueEffectBehaviour.SetEffectInstance(/* … */);
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B11;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public UniqueEffectBehaviour get_Behaviour()
    {
        return Result();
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

    private void set_Behaviour(UniqueEffectBehaviour value)
    {
        TailCall(Unresolved);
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
