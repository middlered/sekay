// Sekai.Mysekai.Timeline.FixtureIdleAnimationItemTrack
namespace Sekai.Mysekai.Timeline;

class FixtureIdleAnimationItemTrack
{
    public FixtureIdleAnimationItemTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.AnimationTrack..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.AnimationTrack..ctor);
    }

}
