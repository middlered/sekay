// Sekai.MCTimeline.CheerClip
namespace Sekai.MCTimeline;

class CheerClip
{
    public CheerClip()
    {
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public string get_AisacKey()
    {
        return Result();
    }

    public float get_FadeInTime()
    {
        return Result();
    }

    public float get_FadeOutTime()
    {
        return Result();
    }

    public float get_Volume()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_AisacKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_FadeInTime(float value)
    {
        return;
    }

    public void set_FadeOutTime(float value)
    {
        return;
    }

    public void set_Volume(float value)
    {
        return;
    }

}
