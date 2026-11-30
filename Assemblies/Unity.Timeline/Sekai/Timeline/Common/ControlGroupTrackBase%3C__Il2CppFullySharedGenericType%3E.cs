// Sekai.Timeline.Common.ControlGroupTrackBase<__Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common;

class ControlGroupTrackBase<__Il2CppFullySharedGenericType>
{
    protected ControlGroupTrackBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    protected TimelineClip[] GetTimelineClips()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Timeline.TrackAsset.get_clips);

    B2:
        UnresolvedCall();
    }

    public TValue get_Default()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsApplyDefault()
    {
        UnresolvedCall();
        return Result();
    }

}
