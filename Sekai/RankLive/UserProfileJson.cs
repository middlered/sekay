// Sekai.RankLive.UserProfileJson
namespace Sekai.RankLive;

class UserProfileJson
{
    public UserProfileJson()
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
