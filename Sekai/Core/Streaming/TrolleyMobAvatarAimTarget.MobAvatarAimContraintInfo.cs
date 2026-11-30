// Sekai.Core.Streaming.TrolleyMobAvatarAimTarget.MobAvatarAimContraintInfo
namespace Sekai.Core.Streaming;

class TrolleyMobAvatarAimTarget.MobAvatarAimContraintInfo
{
    public MobAvatarAimContraintInfo()
    {
        TailCall(System.Object..ctor);
    }

    public AimConstraint get_aimConstraint()
    {
        return Result();
    }

    public MobAvatar get_mobAvatar()
    {
        return Result();
    }

    public void set_aimConstraint(AimConstraint value)
    {
        TailCall(Unresolved);
    }

    public void set_mobAvatar(MobAvatar value)
    {
        TailCall(Unresolved);
    }

}
