// Sekai.UserNameAPIRequest
namespace Sekai;

class UserNameAPIRequest
{
    public UserNameAPIRequest()
    {
        TailCall(System.Object..ctor);
    }

    public UserNameAPIRequest(string userName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

}
