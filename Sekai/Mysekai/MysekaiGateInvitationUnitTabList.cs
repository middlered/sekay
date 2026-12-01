// Sekai.Mysekai.MysekaiGateInvitationUnitTabList
namespace Sekai.Mysekai;

class MysekaiGateInvitationUnitTabList
{
    public MysekaiGateInvitationUnitTabList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.GenericTabList<object, object>..ctor);
    }

}
