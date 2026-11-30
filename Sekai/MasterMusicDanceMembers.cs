// Sekai.MasterMusicDanceMembers
namespace Sekai;

class MasterMusicDanceMembers
{
    public MasterMusicDanceMembers()
    {
        TailCall(System.Object..ctor);
    }

    public DefaultMusicType get_DefaultMusicType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
