// Sekai.MasterMusicAchievement
namespace Sekai;

class MasterMusicAchievement
{
    public MasterMusicAchievement()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        TailCall(CP.TextUtility.Intern);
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
