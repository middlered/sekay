// Sekai.Core.Live.CharacterOverrideClip
namespace Sekai.Core.Live;

class CharacterOverrideClip
{
    public CharacterOverrideClip()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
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

    public void SetTrack(TrackAsset track)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;

    B4:
        TailCall(Unresolved);

    B5:
        // cmp x9, x8
        TailCall(Unresolved);
    }

    public CharacterOverrideTrack get_Track()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    private void set_Track(CharacterOverrideTrack value)
    {
        TailCall(Unresolved);
    }

}
