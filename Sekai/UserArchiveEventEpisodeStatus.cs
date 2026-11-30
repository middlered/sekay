// Sekai.UserArchiveEventEpisodeStatus
namespace Sekai;

class UserArchiveEventEpisodeStatus
{
    public UserArchiveEventEpisodeStatus()
    {
        TailCall(System.Object..ctor);
    }

    public int get_EpisodeId()
    {
        return Result();
    }

    public bool get_IsNotSkipped()
    {
        return Result();
    }

    public EpisodeStatus get_Status()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public StoryType get_StoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
