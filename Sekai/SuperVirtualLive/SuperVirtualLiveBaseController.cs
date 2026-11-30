// Sekai.SuperVirtualLive.SuperVirtualLiveBaseController
namespace Sekai.SuperVirtualLive;

class SuperVirtualLiveBaseController
{
    public SuperVirtualLiveBaseController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Core.VirtualLive.VirtualLiveController..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Core.VirtualLive.VirtualLiveController..ctor);
    }

    protected override void OnLoad()
    {
        return;
    }

    public override void OnUpdateSettings()
    {
        return;
    }

    protected override void PreExit()
    {
        return;
    }

    protected override void Setup()
    {
        return;
    }

    public virtual LiveRoomBase get_MultiplayRoomBase()
    {
        return Result();
    }

}
