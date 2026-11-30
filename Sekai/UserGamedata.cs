// Sekai.UserGamedata
namespace Sekai;

class UserGamedata
{
    public UserGamedata()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}
