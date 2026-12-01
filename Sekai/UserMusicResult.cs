// Sekai.UserMusicResult
namespace Sekai;

class UserMusicResult
{
    public UserMusicResult()
    {
        TailCall(System.Object..ctor);
    }

    public int get_ClearStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    public MusicDifficulty get_MusicDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public MusicPlayType get_MusicPlayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
