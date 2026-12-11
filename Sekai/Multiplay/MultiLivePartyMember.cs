// Sekai.Multiplay.MultiLivePartyMember
namespace Sekai.Multiplay;

class MultiLivePartyMember
{
    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Setup(PlayerInfo player)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        System.String.ToLower(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

}
