// Sekai.Core.Live.StageObjDrawCameraSelectClip
namespace Sekai.Core.Live;

class StageObjDrawCameraSelectClip
{
    public StageObjDrawCameraSelectClip()
    {
        TailCall(Sekai.Timeline.Common.ReferenceClipBase..ctor);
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

    private void OnDestroy()
    {
        return;
    }

    public DisplayCameraLayerKinds get_DisplayCameraLayerKind()
    {
        return Result();
    }

    public override ClipCaps get_clipCaps()
    {
        return Result();
    }

}
