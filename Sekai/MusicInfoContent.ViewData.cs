// Sekai.MusicInfoContent.ViewData
namespace Sekai;

class MusicInfoContent.ViewData
{
    public ViewData(string musicTitle, string musicArtistName, string musicVocalName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_MusicArtistName()
    {
        return Result();
    }

    public string get_MusicTitle()
    {
        return Result();
    }

    public string get_MusicVocalName()
    {
        return Result();
    }

}
