// Sekai.MCTimeline.CharacterUnSpawnClip
namespace Sekai.MCTimeline;

class CharacterUnSpawnClip
{
    public CharacterUnSpawnClip()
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public string get_EffectKey()
    {
        return Result();
    }

    public bool get_UseCharacterFade()
    {
        return Result();
    }

    public void set_EffectKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_UseCharacterFade(bool value)
    {
        return;
    }

}
