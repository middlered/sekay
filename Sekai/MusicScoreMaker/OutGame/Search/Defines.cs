// Sekai.MusicScoreMaker.OutGame.Search.Defines
namespace Sekai.MusicScoreMaker.OutGame.Search;

class Defines
{
    static Defines()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        return Result();
    }

}
