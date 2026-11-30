// Sekai.UserChallengeLivePlayStatus
namespace Sekai;

class UserChallengeLivePlayStatus
{
    public UserChallengeLivePlayStatus()
    {
        TailCall(System.Object..ctor);
    }

    public UserChallengeLivePlayStatus(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public LiveStatus get_LiveStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
