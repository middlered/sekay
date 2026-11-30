// Sekai.VirtualMessageData
namespace Sekai;

class VirtualMessageData
{
    public VirtualMessageData(MasterVirtualLiveSetlist setlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

}
