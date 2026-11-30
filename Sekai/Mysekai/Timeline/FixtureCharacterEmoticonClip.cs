// Sekai.Mysekai.Timeline.FixtureCharacterEmoticonClip
namespace Sekai.Mysekai.Timeline;

class FixtureCharacterEmoticonClip
{
    public FixtureCharacterEmoticonClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public GameObject get_EffectObject()
    {
        return Result();
    }

    public string get_EmoticonName()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_EffectObject(GameObject value)
    {
        TailCall(Unresolved);
    }

}
