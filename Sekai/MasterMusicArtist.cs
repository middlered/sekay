// Sekai.MasterMusicArtist
namespace Sekai;

class MasterMusicArtist
{
    public MasterMusicArtist()
    {
        TailCall(System.Object..ctor);
    }

    public bool ContainsWord(string word, CompareOptions options)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        TailCall(Sekai.Extensions.StringExtensions.ContainsOptions);
    }

    public IEnumerable<string> GetFilteredElementsByWord(string word, CompareOptions options)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B6;
        if (x22 == 0) goto B10;
        UnresolvedCall();

    B6:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if (w0 == 0) goto B9;
        if (x22 == 0) goto B10;
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

}
