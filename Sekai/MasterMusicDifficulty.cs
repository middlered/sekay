// Sekai.MasterMusicDifficulty
namespace Sekai;

class MasterMusicDifficulty
{
    public MasterMusicDifficulty()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if (x0 == 0) goto B2;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B2:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MusicDifficulty get_MusicDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
