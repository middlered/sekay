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

    public IEnumerable<string> GetFilteredElementsByWord(string word)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x8 == 0) goto B39;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B39;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B15;
        MasterMusicArtist.GetFilteredElementsByWord(/* … */);
        if (x0 != 0) goto B21;

    B15:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B17:
        if (w8 == 0) goto B37;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        if (x21 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B39;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B39;
        UnresolvedCall();

    B26:
        if (x8 == 0) goto B39;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B39;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B39;
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B39;
        UnresolvedCall();

    B34:
        return Result();

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B39:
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
