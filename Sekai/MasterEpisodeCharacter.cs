// Sekai.MasterEpisodeCharacter
namespace Sekai;

class MasterEpisodeCharacter
{
    public MasterEpisodeCharacter()
    {
        TailCall(System.Object..ctor);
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
