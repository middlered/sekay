// Sekai.LivePerformance.UberObjectClip
namespace Sekai.LivePerformance;

class UberObjectClip
{
    public UberObjectClip()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        LivePerformance.UberObjectBehaviour.SetUberObjectInstance(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private void OnDestroyPlayable()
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
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public UberObjectBehaviour get_Behaviour()
    {
        return Result();
    }

    public GameObject get_UberObject()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_Behaviour(UberObjectBehaviour value)
    {
        TailCall(Unresolved);
    }

    public void set_UberObject(GameObject value)
    {
        TailCall(Unresolved);
    }

}
