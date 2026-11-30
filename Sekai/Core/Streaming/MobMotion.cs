// Sekai.Core.Streaming.MobMotion
namespace Sekai.Core.Streaming;

class MobMotion
{
    public MobMotion()
    {
        TailCall(System.Object..ctor);
    }

    public static string GetMotion(MobAvatarMotionBehaviour.MotionType motionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #4
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

}
