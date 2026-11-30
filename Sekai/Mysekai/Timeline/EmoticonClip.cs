// Sekai.Mysekai.Timeline.EmoticonClip
namespace Sekai.Mysekai.Timeline;

class EmoticonClip
{
    public EmoticonClip()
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

    public void SetCharacterId(int npcCharacterUnitId)
    {
        return;
    }

    public int get_CharacterUnitId()
    {
        return Result();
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
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_CharacterUnitId(int value)
    {
        return;
    }

    public void set_EffectObject(GameObject value)
    {
        TailCall(Unresolved);
    }

}
