// Sekai.Timeline.Common.ReferenceClipBase
namespace Sekai.Timeline.Common;

class ReferenceClipBase
{
    protected ReferenceClipBase()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    protected virtual void OnChangedParentClip()
    {
        return;
    }

    private void OnEnable()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void OnEnableClip()
    {
        return;
    }

    private void OnValidate()
    {
        return;
    }

}
