// Sekai.Mysekai.Timeline.SEClip
namespace Sekai.Mysekai.Timeline;

class SEClip
{
    public SEClip()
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

    public string get_AssetBundleName()
    {
        return Result();
    }

    public string get_CueName()
    {
        return Result();
    }

    public bool get_StopOnClipExit()
    {
        return Result();
    }

}
