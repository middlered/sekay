// Sekai.MasterMusicAll
namespace Sekai;

class MasterMusicAll
{
    public MasterMusicAll()
    {
        TailCall(System.Object..ctor);
    }

    public bool ContainsWord(string word)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B22;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B22;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        if (x21 == 0) goto B10;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        if (x8 == 0) goto B22;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        return Result();

    B13:
        if (x8 == 0) goto B22;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        return Result();

    B16:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return Result();

    B18:
        if (x8 == 0) goto B22;
        TailCall(Sekai.Extensions.StringExtensions.ContainsOptions);

    B20:
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B22:
        UnresolvedCall();
    }

    public bool ExistDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public MasterMusicDifficulty GetMasterMusicDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int GetPlayLevelByDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public string get_ArtistName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

}
