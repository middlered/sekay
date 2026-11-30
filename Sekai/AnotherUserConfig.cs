// Sekai.AnotherUserConfig
namespace Sekai;

class AnotherUserConfig
{
    public AnotherUserConfig()
    {
        TailCall(System.Object..ctor);
    }

    public FriendRequestStatus get_FriendRequestStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
