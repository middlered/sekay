// Sekai.Mysekai.Timeline.LoopFlagClip
namespace Sekai.Mysekai.Timeline;

class LoopFlagClip
{
    public LoopFlagClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public void ChangeLoopFlagState(bool state, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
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
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B8;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool IsLoopStarted(GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B7;
        return Result();

    B12:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void ResetSkipLoopFlag(GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetSkipLoopFlag(GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SkipLoop(GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public bool get_EnableTalkFlag()
    {
        return Result();
    }

    public bool get_LoopFlag()
    {
        return Result();
    }

    public Action get_OnBehaviourEndAction()
    {
        return Result();
    }

    public Action get_OnBehaviourPlayAction()
    {
        return Result();
    }

    public void set_OnBehaviourEndAction(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnBehaviourPlayAction(Action value)
    {
        TailCall(Unresolved);
    }

}
