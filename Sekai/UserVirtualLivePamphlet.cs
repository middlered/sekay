// Sekai.UserVirtualLivePamphlet
namespace Sekai;

class UserVirtualLivePamphlet
{
    public UserVirtualLivePamphlet()
    {
        TailCall(System.Object..ctor);
    }

    public UserResource CreateUserResourceFromThis()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
