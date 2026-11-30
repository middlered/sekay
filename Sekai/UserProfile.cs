// Sekai.UserProfile
namespace Sekai;

class UserProfile
{
    public UserProfile()
    {
        TailCall(System.Object..ctor);
    }

    public ProfileImageType get_ProfileImageType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
