// Sekai.MasterStreamingLiveTicket
namespace Sekai;

class MasterStreamingLiveTicket
{
    public MasterStreamingLiveTicket()
    {
        TailCall(System.Object..ctor);
    }

    public MasterStreamingLiveTicket.StreamingLiveTicketType get_TicketType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
