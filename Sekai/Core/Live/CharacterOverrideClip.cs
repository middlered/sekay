// Sekai.Core.Live.CharacterOverrideClip
namespace Sekai.Core.Live;

class CharacterOverrideClip
{
    public CharacterOverrideClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;

    B9:
        TailCall(Unresolved);

    B10:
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
