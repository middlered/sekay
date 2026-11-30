// Sekai.UserStreamingLiveTicket
namespace Sekai;

class UserStreamingLiveTicket
{
    public UserStreamingLiveTicket()
    {
        TailCall(System.Object..ctor);
    }

    public UserResource CreateUserResourceFromThis()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return Result();
    }

}
