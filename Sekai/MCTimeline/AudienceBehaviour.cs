// Sekai.MCTimeline.AudienceBehaviour
namespace Sekai.MCTimeline;

class AudienceBehaviour
{
    public AudienceBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherAvatarMotion);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherAvatarMotion);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public AvatarManager get_AvatarManager()
    {
        return Result();
    }

    public int get_MotionId()
    {
        return Result();
    }

    public void set_AvatarManager(AvatarManager value)
    {
        TailCall(Unresolved);
    }

    public void set_MotionId(int value)
    {
        return;
    }

}
