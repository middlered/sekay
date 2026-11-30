// Sekai.UserLoginStatus
namespace Sekai;

class UserLoginStatus
{
    public UserLoginStatus()
    {
        TailCall(System.Object..ctor);
    }

    public LoginStatus get_LoginStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #0
        return Result();
    }

}
