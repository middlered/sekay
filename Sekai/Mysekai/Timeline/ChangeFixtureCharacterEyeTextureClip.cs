// Sekai.Mysekai.Timeline.ChangeFixtureCharacterEyeTextureClip
namespace Sekai.Mysekai.Timeline;

class ChangeFixtureCharacterEyeTextureClip
{
    public ChangeFixtureCharacterEyeTextureClip()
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

    public int get_TextureIndex()
    {
        return Result();
    }

}
