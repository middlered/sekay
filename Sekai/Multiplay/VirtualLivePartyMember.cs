// Sekai.Multiplay.VirtualLivePartyMember
namespace Sekai.Multiplay;

class VirtualLivePartyMember
{
    public VirtualLivePartyMember()
    {
        TailCall(System.Object..ctor);
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public Action<float> get_OnRecvJump()
    {
        return Result();
    }

    public void set_OnRecvJump(Action<float> value)
    {
        TailCall(Unresolved);
    }

}
