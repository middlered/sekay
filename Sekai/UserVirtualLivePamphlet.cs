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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        return Result();
    }

}
